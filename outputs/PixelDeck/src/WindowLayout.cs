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
    sealed class WindowDpiScope:IDisposable {
        readonly IntPtr previous;
        public WindowDpiScope():this(new IntPtr(-4)) {}
        public WindowDpiScope(IntPtr context) {
            previous=SetThreadDpiAwarenessContext(context);
            if(previous==IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error(),"The window DPI context could not be set.");
        }
        public void Dispose() { SetThreadDpiAwarenessContext(previous); }
    }
    [DllImport("user32.dll",SetLastError=true)] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll",SetLastError=true)] static extern bool GetPhysicalCursorPos(out PointerPoint point);
    [DllImport("user32.dll")] static extern IntPtr GetWindowDpiAwarenessContext(IntPtr window);
    delegate bool LayoutWindowCallback(IntPtr window,IntPtr data);
    [DllImport("user32.dll")] static extern bool EnumWindows(LayoutWindowCallback callback,IntPtr data);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr window,StringBuilder text,int count);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr window);
    [StructLayout(LayoutKind.Sequential)] struct WindowBounds { public int left,top,right,bottom; }
    [DllImport("user32.dll",SetLastError=true)] static extern bool GetWindowRect(IntPtr window,out WindowBounds bounds);
    static Rectangle WindowRectangle(IntPtr window) {
        WindowBounds r;if(!GetWindowRect(window,out r)) throw new Win32Exception(Marshal.GetLastWin32Error());
        return Rectangle.FromLTRB(r.left,r.top,r.right,r.bottom);
    }
    static Point MenuPosition(Rectangle anchor,Size size,Rectangle area) {
        int x=anchor.Left,y=anchor.Bottom+6;
        if(y+size.Height>area.Bottom) y=anchor.Top-size.Height-6;
        return new Point(Math.Max(area.Left,Math.Min(x,area.Right-size.Width)),Math.Max(area.Top,Math.Min(y,area.Bottom-size.Height)));
    }
    static Rectangle ScriptMenuAnchor(string[] args) {
        if(args.Length==1) {
            PointerPoint point;if(!GetPhysicalCursorPos(out point)) throw new Win32Exception(Marshal.GetLastWin32Error());
            return new Rectangle(point.x,point.y,0,0);
        }
        if(args.Length!=8) throw new ArgumentException("Invalid script menu anchor.");
        int docked=int.Parse(args[1]),x=int.Parse(args[2]),y=int.Parse(args[3]),w=int.Parse(args[4]),h=int.Parse(args[5]),hostW=int.Parse(args[6]),hostH=int.Parse(args[7]);
        if(docked<0 || docked>4 || w<1 || h<1 || hostW<1 || hostH<1) throw new ArgumentException("Invalid script menu dimensions.");
        string root=Path.GetFullPath(Path.Combine(Root,".."));
        string path=GesturePath(docked>0?DockName(docked):"Actions");
        IntPtr owner=IntPtr.Zero;var ids=new HashSet<uint>();foreach(var p in Process.GetProcessesByName("Rainmeter")) {using(p) ids.Add((uint)p.Id);}
        EnumWindows((window,data)=>{
            uint pid;Native.GetWindowThreadProcessId(window,out pid);if(!ids.Contains(pid)) return true;
            var title=new StringBuilder(1024);GetWindowText(window,title,title.Capacity);
            if(string.Equals(title.ToString(),path,StringComparison.OrdinalIgnoreCase)) {owner=window;return false;}return true;
        },IntPtr.Zero);
        if(owner==IntPtr.Zero) throw new InvalidOperationException("The Scripts widget window is not available.");
        var bounds=WindowRectangle(owner);double sx=(double)bounds.Width/hostW,sy=(double)bounds.Height/hostH;
        return new Rectangle(bounds.Left+(int)Math.Round(x*sx),bounds.Top+(int)Math.Round(y*sy),Math.Max(1,(int)Math.Round(w*sx)),Math.Max(1,(int)Math.Round(h*sy)));
    }
    static Rectangle WindowMenuAnchor(string owner,string[] args){
        if(!GestureNames.Contains(owner))throw new ArgumentException("Unknown menu owner.");
        int x=int.Parse(args[2]),y=int.Parse(args[3]),w=int.Parse(args[4]),h=int.Parse(args[5]),hostW=int.Parse(args[6]),hostH=int.Parse(args[7]);
        if(w<1||h<1||hostW<1||hostH<1)throw new ArgumentException("Invalid menu dimensions.");var windows=GestureWindows();GestureWindow window;if(!windows.TryGetValue(owner,out window))throw new InvalidOperationException("The menu owner is no longer visible.");
        Rectangle b=window.Bounds;return new Rectangle(b.Left+(int)Math.Round(x*b.Width/(double)hostW),b.Top+(int)Math.Round(y*b.Height/(double)hostH),Math.Max(1,(int)Math.Round(w*b.Width/(double)hostW)),Math.Max(1,(int)Math.Round(h*b.Height/(double)hostH)));
    }
    static Point FreeWidgetPosition(Rectangle preferred,Rectangle[] occupied,Rectangle[] areas) {
        const int gap=10;
        Func<Rectangle,bool> free=r=>!occupied.Any(o=>{o.Inflate(gap,gap);return o.IntersectsWith(r);});
        if(areas.Any(a=>a.Contains(preferred)) && !occupied.Any(o=>o.IntersectsWith(preferred))) return preferred.Location;
        Point? best=null;long distance=long.MaxValue;
        foreach(var area in areas) {
            if(area.Width<preferred.Width+16 || area.Height<preferred.Height+16) continue;
            var xs=new HashSet<int>{preferred.Left,area.Left+8,area.Right-preferred.Width-8};
            var ys=new HashSet<int>{preferred.Top,area.Top+8,area.Bottom-preferred.Height-8};
            foreach(var o in occupied) {xs.Add(o.Right+gap);xs.Add(o.Left-preferred.Width-gap);ys.Add(o.Bottom+gap);ys.Add(o.Top-preferred.Height-gap);}
            foreach(int px in xs) foreach(int py in ys) {
                int x=Math.Max(area.Left+8,Math.Min(px,area.Right-preferred.Width-8));
                int y=Math.Max(area.Top+8,Math.Min(py,area.Bottom-preferred.Height-8));
                var candidate=new Rectangle(x,y,preferred.Width,preferred.Height);if(!free(candidate)) continue;
                long dx=(long)x-preferred.Left,dy=(long)y-preferred.Top,d=dx*dx+dy*dy;
                if(d<distance) {distance=d;best=candidate.Location;}
            }
        }
        if(!best.HasValue) throw new InvalidOperationException("No free desktop space for this widget. Move or dock another widget, then retry.");
        return best.Value;
    }
    static void PlaceWidget(string name) {
        if(!GestureNames.Contains(name)||IsDock(name)) throw new ArgumentException("Unknown widget.");
        using(var dpi=new WindowDpiScope())
        using(var guard=new Mutex(false,"Local\\PixelDeck-Placement")) {
            bool acquired;try {acquired=guard.WaitOne(15000);}catch(AbandonedMutexException){acquired=true;}
            if(!acquired) throw new InvalidOperationException("Another widget is still being positioned.");
            try {
                string root=Path.GetFullPath(Path.Combine(Root,".."));
                string saver=Path.GetFullPath(Path.Combine(root,"..","PixelDeckSaver","Saver.ini"));
                string target=name=="ScreenModes"?saver:Path.Combine(root,"Modules",name,name+".ini");
                var ids=new HashSet<uint>();foreach(var p in Process.GetProcessesByName("Rainmeter")) {using(p) ids.Add((uint)p.Id);}
                var occupied=new List<Rectangle>();IntPtr targetWindow=IntPtr.Zero;
                EnumWindows((window,data)=>{
                    uint pid;Native.GetWindowThreadProcessId(window,out pid);if(!ids.Contains(pid) || !IsWindowVisible(window)) return true;
                    var caption=new StringBuilder(1024);GetWindowText(window,caption,caption.Capacity);string path=caption.ToString();
                    if(string.Equals(path,target,StringComparison.OrdinalIgnoreCase)) targetWindow=window;
                    else if(GestureNames.Any(n=>string.Equals(path,GesturePath(n),StringComparison.OrdinalIgnoreCase))) {
                        WindowBounds r;if(GetWindowRect(window,out r) && r.right>r.left && r.bottom>r.top) occupied.Add(Rectangle.FromLTRB(r.left,r.top,r.right,r.bottom));
                    }
                    return true;
                },IntPtr.Zero);
                if(targetWindow==IntPtr.Zero) throw new InvalidOperationException("The widget window is not ready. Pop it out again.");
                var before=WindowRectangle(targetWindow);
                var point=FreeWidgetPosition(before,occupied.ToArray(),Screen.AllScreens.Select(s=>s.WorkingArea).ToArray());
                if(point!=before.Location) {
                    PositionGroup(new[]{new GestureWindow{Name=name,Handle=targetWindow,Bounds=before}},new Point(point.X-before.Left,point.Y-before.Top));
                }
                Rectangle logical;using(var ownerDpi=new WindowDpiScope(GetWindowDpiAwarenessContext(targetWindow)))logical=WindowRectangle(targetWindow);
                Say("position",logical.X,logical.Y);
            } finally {guard.ReleaseMutex();}
        }
    }
    static int Distance(Point first,Point second) {return Math.Max(Math.Abs(first.X-second.X),Math.Abs(first.Y-second.Y));}
}
}
