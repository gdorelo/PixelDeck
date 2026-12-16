using System;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;using System.Drawing.Drawing2D;using System.Drawing.Imaging;using System.IO;using System.Linq;using System.Runtime.InteropServices;using System.Text;using System.Text.RegularExpressions;using System.Threading;using Microsoft.Win32;
namespace PixelDeck {internal static partial class Program {
    const string CompatibilityKey=@"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers";
    static string RasterHome {get{return Path.Combine(StateDir,"PixelCache");}}
    static string CrispStateFile {get{return Path.Combine(StateDir,"CrispRendering.json");}}
    [DllImport("user32.dll")]static extern int GetAwarenessFromDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll")]static extern uint GetDpiForWindow(IntPtr window);
    sealed class DpiWindow:System.Windows.Forms.NativeWindow,IDisposable {
        internal DpiWindow(Rectangle area){CreateHandle(new System.Windows.Forms.CreateParams{Caption="PixelDeck DPI query",X=area.Left+4,Y=area.Top+4,Width=1,Height=1,Style=unchecked((int)0x80000000)});}
        public void Dispose(){if(Handle!=IntPtr.Zero)DestroyHandle();}
    }
    static double MonitorCanvasDpi(Rectangle area){using(var scope=new WindowDpiScope())using(var window=new DpiWindow(area))return Math.Max(96,GetDpiForWindow(window.Handle))/96.0;}
    static IntPtr RainmeterDpiContext(){return GetWindowDpiAwarenessContext(GestureControlWindow("DummyRainWClass","Rainmeter control window"));}
    static double CanvasDpi(IntPtr context,Rectangle area){return GetAwarenessFromDpiAwarenessContext(context)==2?MonitorCanvasDpi(area):1;}
    static int PixelSize(double size){return Math.Max(1,(int)Math.Floor(size+.5));}
    static void PreparePixelImages(bool? crisp=null){
        using(var dpi=new WindowDpiScope()){
            var sizes=new SortedSet<int>();IntPtr context=crisp.HasValue?new IntPtr(crisp.Value?-4:-1):RainmeterDpiContext();
            foreach(var screen in System.Windows.Forms.Screen.AllScreens)foreach(double ui in new[]{.75,1,1.25})foreach(bool fit in new[]{false,true})foreach(int edge in new[]{12,16,24,32,48})sizes.Add(PixelSize(edge*ui*FitForMonitor(screen.Bounds,fit)*CanvasDpi(context,screen.Bounds)));
            foreach(int edge in new[]{12,16,24,32,48})sizes.Add(edge);
            string marker=Path.Combine(RasterHome,"catalog.txt");
            var files=new[]{"Icons","WeatherIcons"}.SelectMany(folder=>Directory.GetFiles(Path.Combine(Root,folder),"*.png",SearchOption.AllDirectories)).Where(f=>!f.EndsWith("separator.png",StringComparison.OrdinalIgnoreCase)).OrderBy(f=>f).ToArray();
            string signature;using(var sha=System.Security.Cryptography.SHA256.Create())signature=Identity(string.Join("|",files.Select(f=>f.Substring(Root.Length)+":"+Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(f))))));
            var prepared=new HashSet<int>();string[] saved=File.Exists(marker)?File.ReadAllLines(marker):new string[0];if(saved.Length>0&&saved[0]==signature)foreach(string line in saved.Skip(1)){int n;if(int.TryParse(line,out n))prepared.Add(n);}
            int[] needed=sizes.Where(n=>!prepared.Contains(n)).ToArray();if(needed.Length==0)return;
            Directory.CreateDirectory(RasterHome);
            foreach(string file in files)using(var source=new Bitmap(file))foreach(int size in needed){string output=Path.Combine(RasterHome,size.ToString(),file.Substring(Root.Length));Directory.CreateDirectory(Path.GetDirectoryName(output));
                using(var bitmap=new Bitmap(size,size,PixelFormat.Format32bppArgb))using(var graphics=Graphics.FromImage(bitmap)){
                    graphics.CompositingMode=CompositingMode.SourceCopy;graphics.InterpolationMode=InterpolationMode.NearestNeighbor;graphics.PixelOffsetMode=PixelOffsetMode.Half;graphics.SmoothingMode=SmoothingMode.None;
                    graphics.DrawImage(source,new Rectangle(0,0,size,size),0,0,source.Width,source.Height,GraphicsUnit.Pixel);bitmap.Save(output,ImageFormat.Png);
                }
            }
            foreach(int n in needed)prepared.Add(n);File.WriteAllLines(marker,new[]{signature}.Concat(prepared.OrderBy(n=>n).Select(n=>n.ToString())).ToArray());
        }
    }
    sealed class CrispMonitor {public WindowBounds Physical,Virtual;public double Dpi;}
    internal sealed class CrispState {
        public string Executable,PreviousCompatibility;
        public bool HadCompatibility,Enabled;
        // Older snapshots were only taken when Rainmeter was using legacy scaling.
        public bool PreviousWasCrisp;
    }
    static string CrispCompatibility(CrispState state,bool enable){
        string previous=state.HadCompatibility?(state.PreviousCompatibility??""):null;
        if(enable==state.PreviousWasCrisp)return previous;
        string[] dpiFlags={"HIGHDPIAWARE","DPIUNAWARE","GDIDPISCALING"};
        var flags=Regex.Split(previous??"",@"\s+")
            .Where(flag=>flag.Length>0 && !dpiFlags.Contains(flag,StringComparer.OrdinalIgnoreCase)).ToList();
        if(flags.Count==0)flags.Add("~");
        flags.Add(enable?"HIGHDPIAWARE":"DPIUNAWARE");
        return string.Join(" ",flags);
    }
    static void WriteCrispCompatibility(string executable,string value){
        using(var key=Registry.CurrentUser.CreateSubKey(CompatibilityKey)){
            if(value==null)key.DeleteValue(executable,false);
            else key.SetValue(executable,value,RegistryValueKind.String);
        }
    }
    static CrispMonitor[] CrispMonitors(){
        using(var dpi=new WindowDpiScope())return System.Windows.Forms.Screen.AllScreens.Select(s=>{var physical=new WindowBounds{left=s.Bounds.Left,top=s.Bounds.Top,right=s.Bounds.Right,bottom=s.Bounds.Bottom};IntPtr monitor=MonitorFromRect(ref physical,2);var logical=new GestureMonitorInfo{Size=40};using(var unaware=new WindowDpiScope(new IntPtr(-1)))GetMonitorInfo(monitor,ref logical);return new CrispMonitor{Physical=physical,Virtual=logical.Screen,Dpi=MonitorCanvasDpi(s.Bounds)};}).ToArray();
    }
    static Point ConvertCrispPoint(Point point,CrispMonitor[] monitors,bool toPhysical){
        Func<CrispMonitor,WindowBounds> source=m=>toPhysical?m.Virtual:m.Physical;var match=monitors.FirstOrDefault(m=>{var r=source(m);return point.X>=r.left&&point.X<r.right&&point.Y>=r.top&&point.Y<r.bottom;})??monitors.OrderBy(m=>{var r=source(m);return Math.Abs((long)point.X-Math.Max(r.left,Math.Min(point.X,r.right)))+Math.Abs((long)point.Y-Math.Max(r.top,Math.Min(point.Y,r.bottom)));}).First();
        var a=source(match);var b=toPhysical?match.Physical:match.Virtual;return new Point(b.left+(int)Math.Round((point.X-a.left)*(double)(b.right-b.left)/(a.right-a.left)),b.top+(int)Math.Round((point.Y-a.top)*(double)(b.bottom-b.top)/(a.bottom-a.top)));
    }
    static void SaveCrispLayout(Dictionary<string,int> values){string path=Path.Combine(Root,"Layout.inc"),text=File.ReadAllText(path);foreach(var pair in values)text=Regex.Replace(text,@"(?m)^"+pair.Key+@"=-?\d+",pair.Key+"="+pair.Value);File.WriteAllText(path,text,new UTF8Encoding(false));}
    static void StartCrispRainmeter(string executable){
        var start=new ProcessStartInfo(executable){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden};
        // AppCompat adds this to Rainmeter's environment and its descendants.
        // Let the restarted app resolve its own newly saved registry setting.
        start.EnvironmentVariables.Remove("__COMPAT_LAYER");
        using(var process=Process.Start(start)){}
    }
    static void SwitchCrisp(bool enable){
        string worker=Path.Combine(Root,"PixelDeck.Restart.exe");
        if(!File.Exists(worker))throw new FileNotFoundException("The pixel-rendering restart helper is missing. Update Pixel Deck before changing rendering.",worker);
        // RunCommand kills its job when Rainmeter exits, including child processes.
        // Ask Rainmeter itself to launch the windowless worker outside that job.
        DeckBang("!Execute ["+Quote(worker)+" "+Quote(enable?"enable":"disable")+"]");
        Say("OK","Changing pixel rendering; the docks will return after Rainmeter restarts");
    }
    static void SwitchCrispWorker(bool enable){ApplyCrispRendering(enable,false);}
    static bool KeepCrispOptOut(CrispState state,string executable){
        return state!=null && !state.Enabled && string.Equals(state.Executable,executable,StringComparison.OrdinalIgnoreCase);
    }
    static void ApplyCrispRendering(bool enable,bool useDefault){
        using(var gate=new Mutex(false,"Local\\PixelDeck-Gesture")){
            bool acquired;try{acquired=gate.WaitOne(2000);}catch(AbandonedMutexException){acquired=true;}if(!acquired)throw new InvalidOperationException("Finish moving the widgets, then retry crisp rendering.");
            try{using(var dpi=new WindowDpiScope()){
                IntPtr control=GestureControlWindow("DummyRainWClass","Rainmeter control window");
                if(control==IntPtr.Zero)throw new InvalidOperationException("Rainmeter is not running.");
                uint pid;Native.GetWindowThreadProcessId(control,out pid);
                using(var rainmeter=Process.GetProcessById((int)pid)){
                string exe=rainmeter.MainModule.FileName;
                bool wasCrisp=GetAwarenessFromDpiAwarenessContext(RainmeterDpiContext())==2;
                byte[] savedState=File.Exists(CrispStateFile)?File.ReadAllBytes(CrispStateFile):null;
                CrispState state=savedState==null?null:Json.Deserialize<CrispState>(File.ReadAllText(CrispStateFile));
                if(useDefault&&KeepCrispOptOut(state,exe)){Say("OK","Kept your saved rendering preference");return;}
                var ready=Stopwatch.StartNew();while(GestureWindows().Count==0){if(ready.ElapsedMilliseconds>5000)throw new InvalidOperationException("Use the installed PixelDeck helper while its widgets are open.");Thread.Sleep(100);}
                if(wasCrisp==enable){PreparePixelImages();UpdateUiMap(false);Say("OK",enable?"Crisp rendering is active":"Legacy rendering is active");return;}
                string existingCompatibility;
                using(var key=Registry.CurrentUser.OpenSubKey(CompatibilityKey))existingCompatibility=key==null?null:key.GetValue(exe) as string;
                if(state==null || !string.Equals(state.Executable,exe,StringComparison.OrdinalIgnoreCase)){
                    state=new CrispState{Executable=exe,HadCompatibility=existingCompatibility!=null,
                        PreviousCompatibility=existingCompatibility,PreviousWasCrisp=wasCrisp};
                }
                var monitors=CrispMonitors();var windows=GestureWindows();var layout=DockLayout();
                // Save the visible bounds before exiting. Hidden floating memories
                // are converted through the same monitor-coordinate mapping.
                var positions=new Dictionary<string,int>();foreach(string name in GestureNames){string prefix=IsDock(name)?"Dock"+DockId(name):name;int x,y;if(!layout.TryGetValue(prefix+"X",out x)||!layout.TryGetValue(prefix+"Y",out y))continue;Point p=ConvertCrispPoint(new Point(x,y),monitors,enable);GestureWindow window;if(windows.TryGetValue(name,out window)){p=enable?window.Bounds.Location:ConvertCrispPoint(window.Bounds.Location,monitors,false);}positions[prefix+"X"]=p.X;positions[prefix+"Y"]=p.Y;}
                if(positions.ContainsKey("Dock1X")){positions["DeckX"]=positions["Dock1X"];positions["DeckY"]=positions["Dock1Y"];}
                var wait=Stopwatch.StartNew();while(Process.GetProcessesByName("PixelDeck").Any(p=>p.Id!=Process.GetCurrentProcess().Id)){if(wait.ElapsedMilliseconds>5000)throw new InvalidOperationException("Close the open PixelDeck dropdown or dialog before changing rendering.");Thread.Sleep(100);}
                PreparePixelImages(enable);
                string layoutPath=Path.Combine(Root,"Layout.inc");
                byte[] savedLayout=File.ReadAllBytes(layoutPath);
                byte[] savedMap=File.Exists(UiMapFile)?File.ReadAllBytes(UiMapFile):null;
                QuitCrispRainmeter(exe);
                if(!rainmeter.WaitForExit(8000))throw new InvalidOperationException("Rainmeter did not close normally; no DPI override was applied.");
                try{
                    WriteCrispCompatibility(exe,CrispCompatibility(state,enable));
                    SaveCrispLayout(positions);
                    var map=new Dictionary<string,double>();foreach(string name in GestureNames){string prefix=IsDock(name)?"Dock"+DockId(name):name;int x,y;if(!positions.TryGetValue(prefix+"X",out x)||!positions.TryGetValue(prefix+"Y",out y))continue;Point physical=enable?new Point(x,y):ConvertCrispPoint(new Point(x,y),monitors,true);var m=monitors.FirstOrDefault(t=>physical.X>=t.Physical.left&&physical.X<t.Physical.right&&physical.Y>=t.Physical.top&&physical.Y<t.Physical.bottom)??monitors[0];map[name]=FitForMonitor(Rectangle.FromLTRB(m.Physical.left,m.Physical.top,m.Physical.right,m.Physical.bottom),CurrentAutoFit())*(enable?m.Dpi:1);}
                    SaveUiMap(map);
                    state.Enabled=enable;File.WriteAllText(CrispStateFile,Json.Serialize(state));
                    StartCrispRainmeter(exe);
                    var timeout=Stopwatch.StartNew();
                    while(GestureWindows().Count==0){if(timeout.ElapsedMilliseconds>10000)throw new InvalidOperationException("Rainmeter restarted, but its widgets have not opened yet.");Thread.Sleep(150);}
                    if((GetAwarenessFromDpiAwarenessContext(RainmeterDpiContext())==2)!=enable)
                        throw new InvalidOperationException("Windows did not apply the requested rendering mode.");
                }catch{
                    RestoreCrispRendering(exe,existingCompatibility,layoutPath,savedLayout,savedMap,savedState);
                    throw;
                }
                PreparePixelImages();UpdateUiMap(false);DeckCall("RefreshSuite()");
                Say("OK",enable?"Crisp native rendering enabled; physical layout preserved":"Windows scaling enabled; physical layout preserved");
                }
            }}finally{gate.ReleaseMutex();}
        }
    }

    static void QuitCrispRainmeter(string executable){
        using(var command=Process.Start(new ProcessStartInfo(executable,"!Quit"){UseShellExecute=false,CreateNoWindow=true})){}
    }

    static void RestoreCrispRendering(string exe,string compatibility,string layoutPath,byte[] layout,byte[] map,byte[] state){
        IntPtr control=GestureControlWindow("DummyRainWClass","Rainmeter control window");
        if(control!=IntPtr.Zero){
            uint pid;Native.GetWindowThreadProcessId(control,out pid);
            using(var process=Process.GetProcessById((int)pid)){
                if(!string.Equals(process.MainModule.FileName,exe,StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Another Rainmeter installation opened during the rendering change.");
                QuitCrispRainmeter(exe);
                if(!process.WaitForExit(8000))throw new InvalidOperationException("Rainmeter did not close to restore the previous rendering mode.");
            }
        }
        try{
            WriteCrispCompatibility(exe,compatibility);
            File.WriteAllBytes(layoutPath,layout);
            if(map==null)File.Delete(UiMapFile);else File.WriteAllBytes(UiMapFile,map);
            if(state==null)File.Delete(CrispStateFile);else File.WriteAllBytes(CrispStateFile,state);
        }finally{StartCrispRainmeter(exe);}
    }
}}
