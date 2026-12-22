using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace PixelDeck {
internal static partial class Program {
    static readonly string[] GestureNames={"Deck","Dock2","Dock3","Dock4","Discord","Audio","Services","Actions","Clock","Weather","NowPlaying","ScreenModes","System","TextFiles","Whisper"};
    sealed class GestureWindow {internal string Name;internal IntPtr Handle;internal Rectangle Bounds;}
    sealed class SelectionState {public string[] names=new string[0];}
    sealed class SnapResult {internal Point Offset;internal string Target;}
    sealed class SnapMotion {
        double x,y;
        internal Point Step(Point desired,double seconds){
            // The pointer itself stays direct. Only the magnetic correction eases,
            // including when a sticky target releases or changes.
            double alpha=1-Math.Exp(-Math.Max(0,Math.Min(.032,seconds))/.032);
            x+=(desired.X-x)*alpha;y+=(desired.Y-y)*alpha;
            if(Math.Abs(desired.X-x)<.1)x=desired.X;if(Math.Abs(desired.Y-y)<.1)y=desired.Y;
            return new Point((int)Math.Round(x),(int)Math.Round(y));
        }
    }
    sealed class MonitorSnapGate {
        Rectangle active,pending;double entered;bool waiting;
        internal MonitorSnapGate(Rectangle start,Rectangle[] screens){active=screens.FirstOrDefault(s=>s.Contains(start));}
        internal Rectangle Step(Rectangle moving,Rectangle[] screens,double seconds){
            Rectangle containing=screens.FirstOrDefault(s=>s.Contains(moving));
            if(containing.IsEmpty){active=Rectangle.Empty;pending=Rectangle.Empty;waiting=false;return Rectangle.Empty;}
            if(containing==active)return active;
            if(!waiting || containing!=pending){pending=containing;entered=seconds;waiting=true;return Rectangle.Empty;}
            if(seconds-entered<.120)return Rectangle.Empty;
            active=containing;waiting=false;return active;
        }
    }
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="FindWindowW")] static extern IntPtr GestureControlWindow(string className,string title);
    [StructLayout(LayoutKind.Sequential)] struct GestureMonitorInfo {internal int Size;internal WindowBounds Screen,Work;internal uint Flags;}
    [DllImport("user32.dll")] static extern IntPtr MonitorFromRect(ref WindowBounds bounds,uint flags);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern bool GetMonitorInfo(IntPtr monitor,ref GestureMonitorInfo info);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern bool WritePrivateProfileString(string section,string key,string value,string file);
    [StructLayout(LayoutKind.Sequential)] struct GestureCopyData {internal UIntPtr Kind;internal uint Bytes;internal IntPtr Text;}
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern IntPtr SendMessageTimeout(IntPtr window,uint message,IntPtr sender,ref GestureCopyData data,uint flags,uint milliseconds,out UIntPtr result);
    static string SelectionFile {get{return Path.Combine(StateDir,"Selection.json");}}
    static void LayoutPolicy(){
        string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"Rainmeter","Rainmeter.ini");
        foreach(string name in GestureNames){string config=GestureConfig(name);
            if(!WritePrivateProfileString(config,"SavePosition","0",file))throw new Win32Exception(Marshal.GetLastWin32Error());}
        Say("OK","Suite positions are saved by PixelDeck at release.");
    }
    static void SelectionClick(string name){if(!GestureNames.Contains(name))throw new ArgumentException("Unknown widget.");if(GetAsyncKeyState(17)<0 && GetAsyncKeyState(18)>=0)SelectionCommand(name);}
    static Dictionary<string,GestureWindow> GestureWindows() {
        string deck=Path.GetFullPath(Path.Combine(Root,".."));
        var paths=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        foreach(string name in GestureNames)paths[GesturePath(name)]=name;
        var pids=new HashSet<uint>();foreach(var process in Process.GetProcessesByName("Rainmeter"))using(process)pids.Add((uint)process.Id);
        var result=new Dictionary<string,GestureWindow>();
        EnumWindows((window,data)=>{uint pid;Native.GetWindowThreadProcessId(window,out pid);if(!pids.Contains(pid)||!IsWindowVisible(window))return true;
            var title=new StringBuilder(1024);GetWindowText(window,title,title.Capacity);string name;
            if(paths.TryGetValue(title.ToString(),out name)){
                result[name]=new GestureWindow{Name=name,Handle=window,Bounds=WindowRectangle(window)};
            }return true;
        },IntPtr.Zero);return result;
    }
    static HashSet<string> SelectedNames(Dictionary<string,GestureWindow> windows) {
        SelectionState state=null;try{if(File.Exists(SelectionFile))state=Json.Deserialize<SelectionState>(File.ReadAllText(SelectionFile));}catch(IOException){}
        return new HashSet<string>((state==null||state.names==null?new string[0]:state.names).Where(name=>windows.ContainsKey(name)));
    }
    static void GestureBatch(IEnumerable<string> commands) {
        string body=string.Concat(commands.Select(command=>"["+command+"]"));if(body.Length==0)return;
        // Same WM_COPYDATA command transport as Rainmeter.exe, without launching
        // a process whenever the snap target changes. Never retry a timed-out write.
        IntPtr window=GestureControlWindow("DummyRainWClass","Rainmeter control window");if(window==IntPtr.Zero)throw new InvalidOperationException("Rainmeter is not running.");
        GestureSend(window,body);
    }
    static void GestureSend(IntPtr window,string body) {
        IntPtr memory=Marshal.StringToHGlobalUni(body);try{
            var data=new GestureCopyData{Kind=new UIntPtr(1),Bytes=(uint)((body.Length+1)*2),Text=memory};UIntPtr result;
            if(SendMessageTimeout(window,0x4A,IntPtr.Zero,ref data,3,1000,out result)==IntPtr.Zero)throw new InvalidOperationException("Rainmeter did not confirm the gesture command.");
        }finally{Marshal.FreeHGlobal(memory);}
    }
    static string GestureCall(string name,string command) {
        string measure=IsDock(name)?"Dashboard":name=="ScreenModes"?"Widget":"Module";
        string config=GestureConfig(name);
        return "!CommandMeasure "+measure+" "+Quote(command)+" "+Quote(config);
    }
    static void SaveSelection(HashSet<string> selected,Dictionary<string,GestureWindow> windows) {
        Directory.CreateDirectory(StateDir);File.WriteAllText(SelectionFile,Json.Serialize(new SelectionState{names=selected.ToArray()}));
        GestureBatch(windows.Keys.Select(name=>GestureCall(name,"Selected("+(selected.Contains(name)?1:0)+")")));
    }
    static void SelectionCommand(string action) {
        using(var dpi=new WindowDpiScope()) {
            var windows=GestureWindows();var selected=SelectedNames(windows);
            if(action=="clear")selected.Clear();else if(GestureNames.Contains(action)){if(!selected.Add(action))selected.Remove(action);}else if(action!="sync")throw new ArgumentException("Choose a visible widget, clear or sync.");
            SaveSelection(selected,windows);Say("OK","Selection updated");
        }
    }
    static Rectangle GroupBounds(IEnumerable<GestureWindow> windows) {return windows.Select(w=>w.Bounds).Aggregate(Rectangle.Union);}
    static SnapResult Magnet(Rectangle moving,Dictionary<string,Rectangle> targets,string sticky,int threshold) {
        var best=new SnapResult{Offset=Point.Empty};int score=int.MaxValue;
        foreach(var target in targets) {
            Rectangle t=target.Value;int range=target.Key==sticky?threshold+20:threshold,gap=8;
            int verticalGap=Math.Max(t.Top-moving.Bottom,moving.Top-t.Bottom),horizontalGap=Math.Max(t.Left-moving.Right,moving.Left-t.Right);
            var xs=new List<int>();var ys=new List<int>();
            if(verticalGap<=range){xs.Add(t.Right+gap-moving.Left);xs.Add(t.Left-gap-moving.Right);if(verticalGap>=0){xs.Add(t.Left-moving.Left);xs.Add(t.Right-moving.Right);}}
            if(horizontalGap<=range){ys.Add(t.Bottom+gap-moving.Top);ys.Add(t.Top-gap-moving.Bottom);if(horizontalGap>=0){ys.Add(t.Top-moving.Top);ys.Add(t.Bottom-moving.Bottom);}}
            var eligibleX=xs.Where(x=>Math.Abs(x)<=range).OrderBy(value=>Math.Abs(value)).ToArray();var eligibleY=ys.Where(y=>Math.Abs(y)<=range).OrderBy(value=>Math.Abs(value)).ToArray();
            if(eligibleX.Length==0 && eligibleY.Length==0)continue;
            int dx=eligibleX.Length==0?0:eligibleX[0],dy=eligibleY.Length==0?0:eligibleY[0];
            Rectangle proposed=moving;proposed.Offset(dx,dy);if(proposed.IntersectsWith(t))continue;
            int candidate=Math.Abs(dx)+Math.Abs(dy)+(eligibleX.Length==0||eligibleY.Length==0?12:0)-(target.Key==sticky?4:0);
            if(candidate<score){score=candidate;best=new SnapResult{Offset=new Point(dx,dy),Target=target.Key};}
        }
        return best;
    }
    static SnapResult SnapOnMonitor(Rectangle proposed,Rectangle screen,Dictionary<string,Rectangle> targets,string sticky,bool disabled){
        if(disabled || screen.IsEmpty)return new SnapResult{Offset=Point.Empty};
        var local=targets.Where(t=>screen.Contains(t.Value)).ToDictionary(t=>t.Key,t=>t.Value);
        var snap=Magnet(proposed,local,sticky,36);Rectangle result=proposed;result.Offset(snap.Offset);
        return screen.Contains(result)?snap:new SnapResult{Offset=Point.Empty};
    }
    static void FinishWidgetGesture(GestureWindow[] group,string glow,bool moved,HashSet<string> selected,Dictionary<string,GestureWindow> windows){
        var commands=group.Select(window=>GestureCall(window.Name,"EndDrag()")).ToList();
        if(glow!=null)commands.Add(GestureCall(glow,"Glow(0)"));GestureBatch(commands);
        if(moved && selected.Count>0)SaveSelection(new HashSet<string>(),windows);
    }
    static void PositionGroup(GestureWindow[] group,Point delta) {
        // Move through Rainmeter's command receiver so its logical coordinates
        // and layered redraws stay in sync. Direct OS moves can be pulled back
        // by the next redraw. One IPC batch handles the complete group.
        var commands=group.Select(window=>{
            Rectangle current=WindowRectangle(window.Handle);int left=window.Bounds.X+delta.X,top=window.Bounds.Y+delta.Y;
            var target=new WindowBounds{left=left,top=top,right=left+current.Width,bottom=top+current.Height};
            IntPtr monitor=MonitorFromRect(ref target,2);var physical=new GestureMonitorInfo{Size=40};var owner=new GestureMonitorInfo{Size=40};
            if(!GetMonitorInfo(monitor,ref physical))throw new Win32Exception(Marshal.GetLastWin32Error());
            using(var ownerDpi=new WindowDpiScope(GetWindowDpiAwarenessContext(window.Handle)))if(!GetMonitorInfo(monitor,ref owner))throw new Win32Exception(Marshal.GetLastWin32Error());
            // Monitor origins stay fixed while DPI-unaware monitor sizes scale.
            // Project into the destination monitor's space to avoid the virtual
            // coordinate gaps between differently scaled monitors.
            int x=(int)Math.Round(owner.Screen.left+(left-physical.Screen.left)*(double)(owner.Screen.right-owner.Screen.left)/(physical.Screen.right-physical.Screen.left));
            int y=(int)Math.Round(owner.Screen.top+(top-physical.Screen.top)*(double)(owner.Screen.bottom-owner.Screen.top)/(physical.Screen.bottom-physical.Screen.top));
            string config=GestureConfig(window.Name);
            return "!Move "+x+" "+y+" "+Quote(config);
        });
        // A skin receiver executes synchronously in its window context; the main
        // control receiver queues commands and can use a different DPI context.
        GestureSend(group[0].Handle,string.Concat(commands.Select(command=>"["+command+"]")));
        // Rainmeter queues received commands on its UI thread. Confirm this
        // frame before sending another one, so delayed frames cannot pile up.
        var applied=Stopwatch.StartNew();
        while(group.Any(window=>Distance(WindowRectangle(window.Handle).Location,new Point(window.Bounds.X+delta.X,window.Bounds.Y+delta.Y))>1)){
            if(applied.ElapsedMilliseconds>=100){var stalled=group.First(window=>Distance(WindowRectangle(window.Handle).Location,new Point(window.Bounds.X+delta.X,window.Bounds.Y+delta.Y))>1);throw new InvalidOperationException("Rainmeter did not confirm "+stalled.Name+" movement: expected "+(stalled.Bounds.X+delta.X)+","+(stalled.Bounds.Y+delta.Y)+"; observed "+WindowRectangle(stalled.Handle).Location+".");}
            Thread.Sleep(1);
        }
    }
    static Point DockDropPosition(Rectangle dock,Rectangle work,bool fullHeight,Rectangle[] otherDocks) {
        int right=Math.Max(work.Left,work.Right-dock.Width);
        int bottom=Math.Max(work.Top,work.Bottom-dock.Height);
        int x=Math.Max(work.Left,Math.Min(dock.Left,right));
        int y=fullHeight?work.Top:Math.Max(work.Top,Math.Min(dock.Top,bottom));
        int height=fullHeight?work.Height:Math.Min(dock.Height,work.Bottom-y);
        var footprint=new Rectangle(x,y,dock.Width,height);
        var neighbours=otherDocks.Where(other=>other.IntersectsWith(work)&&other.Top<footprint.Bottom&&other.Bottom>footprint.Top).ToArray();
        if(neighbours.Any(other=>other.IntersectsWith(footprint))){
            const int gap=8;
            x=neighbours.SelectMany(other=>new[]{other.Left-dock.Width-gap,other.Right+gap})
                .Concat(new[]{work.Left,right}).Distinct()
                .Where(left=>left>=work.Left&&left<=right)
                .Where(left=>!neighbours.Any(other=>other.IntersectsWith(new Rectangle(left,y,dock.Width,height))))
                .OrderBy(left=>Math.Abs(left-x)).DefaultIfEmpty(x).First();
        }
        return new Point(x,y);
    }
    static void SettleDroppedDock(GestureWindow dock,Rectangle work,bool fullHeight,Rectangle[] otherDocks) {
        Rectangle actual=WindowRectangle(dock.Handle);
        Point drop=DockDropPosition(actual,work,fullHeight,otherDocks);
        if(drop!=actual.Location)PositionGroup(new[]{dock},new Point(drop.X-dock.Bounds.X,drop.Y-dock.Bounds.Y));
    }
    static void WidgetGesture(string name) {
        if(!GestureNames.Contains(name))throw new ArgumentException("Unknown widget.");
        using(var mutex=new Mutex(false,"Local\\PixelDeck-Gesture")) {
            bool acquired=false;try{try{acquired=mutex.WaitOne(1500);}catch(AbandonedMutexException){acquired=true;}if(!acquired)return;
            using(var dpi=new WindowDpiScope()) {
                PointerPoint start;GetPhysicalCursorPos(out start);
                var windows=GestureWindows();if(!windows.ContainsKey(name))throw new InvalidOperationException("That widget is no longer visible.");
                var selected=SelectedNames(windows);
                if(GetAsyncKeyState(17)<0){if(!selected.Add(name))selected.Remove(name);SaveSelection(selected,windows);Say("OK","Ctrl-click selection updated");return;}
                if(GetAsyncKeyState(1)>=0){Say("OK","Gesture ended");return;}
                if(!selected.Contains(name) && selected.Count>0){selected.Clear();SaveSelection(selected,windows);}
                GestureWindow[] group=selected.Count==0?new[]{windows[name]}:selected.Select(id=>windows[id]).ToArray();
                var ids=new HashSet<string>(group.Select(w=>w.Name));var targets=windows.Where(w=>!ids.Contains(w.Key)).ToDictionary(w=>w.Key,w=>w.Value.Bounds);
                Rectangle bounds=GroupBounds(group);Point previous=Point.Empty;string glow=null;var watch=Stopwatch.StartNew();var motion=new SnapMotion();double lastFrame=0;bool moved=false;
                var screens=Screen.AllScreens.Select(s=>s.Bounds).ToArray();var gate=new MonitorSnapGate(bounds,screens);
                bool singleDock=group.Length==1&&IsDock(name);
                bool tallDock=singleDock&&LayoutValue(DockLayout(),"Dock"+DockId(name)+"FullHeight",0)==1;
                bool cancelled=false;
                GestureBatch(group.Select(w=>GestureCall(w.Name,"BeginDrag()")));
                try{
                    while(GetAsyncKeyState(1)<0 && watch.ElapsedMilliseconds<60000){
                        if(GetAsyncKeyState(27)<0){cancelled=true;PositionGroup(group,Point.Empty);break;}
                        PointerPoint pointer;GetPhysicalCursorPos(out pointer);Point rawDelta=new Point(pointer.x-start.x,pointer.y-start.y),delta=rawDelta;
                        if(tallDock){Rectangle destination=bounds;destination.Offset(rawDelta.X,0);rawDelta.Y=MonitorRectangle(destination,true).Top-bounds.Top;delta=rawDelta;}
                        if(!moved && Math.Abs(rawDelta.X)<4 && Math.Abs(rawDelta.Y)<4){Thread.Sleep(8);continue;}moved=true;
                        Rectangle proposed=bounds;proposed.Offset(delta);double frame=watch.Elapsed.TotalSeconds;
                        Rectangle screen=gate.Step(proposed,screens,frame);
                        SnapResult snap=SnapOnMonitor(proposed,screen,targets,glow,GetAsyncKeyState(18)<0);
                        delta.Offset(snap.Offset);
                        if(snap.Target==null && GetAsyncKeyState(18)>=0 && !screen.IsEmpty){Rectangle area=Screen.FromRectangle(screen).WorkingArea;
                            if(Math.Abs(proposed.Left-area.Left)<28)delta.X+=area.Left-proposed.Left;else if(Math.Abs(proposed.Right-area.Right)<28)delta.X+=area.Right-proposed.Right;
                            if(Math.Abs(proposed.Top-area.Top)<28)delta.Y+=area.Top-proposed.Top;else if(Math.Abs(proposed.Bottom-area.Bottom)<28)delta.Y+=area.Bottom-proposed.Bottom;
                        }
                        Rectangle snapped=bounds;snapped.Offset(delta);if(!screen.IsEmpty && !screen.Contains(snapped)){delta=rawDelta;snap=new SnapResult{Offset=Point.Empty};}
                        Point correction=motion.Step(new Point(delta.X-rawDelta.X,delta.Y-rawDelta.Y),frame-lastFrame);lastFrame=frame;delta=new Point(rawDelta.X+correction.X,rawDelta.Y+correction.Y);
                        if(snap.Target!=glow){var commands=new List<string>();if(glow!=null)commands.Add(GestureCall(glow,"Glow(0)"));glow=snap.Target;if(glow!=null)commands.Add(GestureCall(glow,"Glow(1)"));GestureBatch(commands);}
                        if(delta!=previous){PositionGroup(group,delta);previous=delta;}
                        Thread.Sleep(8);
                    }
                    // While dragging a dock can cross a seam. At release keep the header
                    // and the full width inside the monitor where the pointer dropped it.
                    PointerPoint release;
                    if(moved&&!cancelled&&singleDock&&GetPhysicalCursorPos(out release)){
                        Rectangle work=MonitorRectangle(new Rectangle(release.x,release.y,1,1),true);
                        Rectangle[] others=GetAsyncKeyState(18)<0?new Rectangle[0]:GestureWindows()
                            .Where(w=>w.Key!=name&&IsDock(w.Key)).Select(w=>w.Value.Bounds).ToArray();
                        SettleDroppedDock(group[0],work,tallDock,others);
                    }
                }finally{
                    // The last IPC batch already updated Rainmeter's coordinates.
                    // Persist them only after the dock's final placement.
                    FinishWidgetGesture(group,glow,moved,selected,windows);
                }
                Say("OK","Widget group moved");
            }
            }finally{if(acquired)mutex.ReleaseMutex();}
        }
        UpdateUiMap(true);
    }
}
}
