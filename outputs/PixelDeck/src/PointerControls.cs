using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace PixelDeck {
internal static partial class Program {
    [StructLayout(LayoutKind.Sequential)] struct PointerPoint { public int x,y; }
    [DllImport("user32.dll")] static extern bool GetCursorPos(out PointerPoint point);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    static string RainmeterPath() { using(var process=Process.GetProcessesByName("Rainmeter")[0]) return process.MainModule.FileName; }
    static void RainmeterCommand(string executable,string measure,string command,string config) {
        using(var process=Process.Start(new ProcessStartInfo {FileName=executable,Arguments="!CommandMeasure "+Quote(measure)+" "+Quote(command)+" "+Quote(config),UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden})) { if(!process.WaitForExit(2000)) throw new InvalidOperationException("Rainmeter is not responding."); }
    }
    static void DragResize(int initialWidth,int initialHeight,string owner="Deck") {
        if(!IsDock(owner))throw new ArgumentException("Choose a dock.");
        if(initialWidth<348 || initialHeight<44) throw new ArgumentException("Invalid starting size.");
        if(GetAsyncKeyState(1)>=0) { Say("OK","Resize gesture ended");return; }
        using(var gate=new Mutex(false,"Local\\PixelDeck-Gesture")) {
        bool acquired=false;try{try{acquired=gate.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}if(!acquired)return;
        using(var dpi=new WindowDpiScope()) {
        var windows=GestureWindows();if(!windows.ContainsKey(owner))throw new InvalidOperationException("That dock is not visible.");
        double pixelsPerUnit=windows[owner].Bounds.Width/(double)initialWidth;
        bool keepFull=LayoutValue(DockLayout(),"Dock"+DockId(owner)+"FullHeight",0)==1,initialFull=keepFull;
        PointerPoint start,current;GetPhysicalCursorPos(out start);int width=initialWidth,height=initialHeight,lastWidth=initialWidth,lastHeight=initialHeight;bool lastFull=keepFull,cancelled=false;
        var watch=Stopwatch.StartNew();
        while(GetAsyncKeyState(1)<0 && watch.ElapsedMilliseconds<20000) {
            if(GetAsyncKeyState(27)<0){cancelled=true;break;}
            GetPhysicalCursorPos(out current);if(Math.Abs(current.y-start.y)>=10)keepFull=false;
            Size size=ResizePlan(initialWidth,initialHeight,current.x-start.x,current.y-start.y,pixelsPerUnit,keepFull);width=size.Width;height=size.Height;
            if(width!=lastWidth || height!=lastHeight || keepFull!=lastFull) { GestureBatch(new[]{GestureCall(owner,"SetSize("+width+","+height+",false,"+(keepFull?"true":"false")+")")});lastWidth=width;lastHeight=height;lastFull=keepFull; }
            Thread.Sleep(16);
        }
        bool unchanged=width==initialWidth&&height==initialHeight&&keepFull==initialFull;
        GestureBatch(new[]{GestureCall(owner,cancelled||unchanged?"CancelResize()":"SetSize("+width+","+height+",true,"+(keepFull?"true":"false")+")"),GestureCall(owner,"ResizeFinished()")});Say("OK",cancelled?"Resize cancelled":"Dock resized");
        }
        }finally{if(acquired)gate.ReleaseMutex();}}
    }
    static Size ResizePlan(int width,int height,int dx,int dy,double pixelsPerUnit,bool keepFull){
        if(pixelsPerUnit<=0)throw new ArgumentException("Invalid resize scale.");
        return new Size(Math.Max(348,width+(int)Math.Round(dx/pixelsPerUnit)),keepFull?height:Math.Max(44,height+(int)Math.Round(dy/pixelsPerUnit)));
    }
    static void DragWidgetHeight(string widget,int dock,int initial,int scale) {
        if((widget!="TextFiles"&&widget!="Whisper")||dock<0||dock>4||scale<200||scale>5000)return;
        string target="!CommandMeasure "+(dock>0?widget+"_UI":"UI")+" ";
        string config=" "+Quote(GestureConfig(dock>0?DockName(dock):widget));
        PointerPoint start,point;GetPhysicalCursorPos(out start);
        int last=initial;var watch=Stopwatch.StartNew();
        while(GetAsyncKeyState(1)<0 && watch.ElapsedMilliseconds<20000){
            if(GetAsyncKeyState(27)<0){last=initial;break;}
            GetPhysicalCursorPos(out point);
            int next=Math.Max(widget=="Whisper"?148:210,Math.Min(widget=="Whisper"?320:880,initial+(int)Math.Round((point.y-start.y)*1000.0/scale)));
            if(next!=last){GestureBatch(new[]{target+Quote("ResizeWidget("+next+",0)")+config});last=next;}
            Thread.Sleep(16);
        }
        GestureBatch(new[]{target+Quote("ResizeWidget("+last+",1)")+config});
    }
    static void DragVolume(int barLeft,int barWidth,int dock=0) {
        if(barWidth<1 || barWidth>2000) throw new ArgumentException("Invalid volume track width.");
        if(GetAsyncKeyState(1)>=0) { Say("OK","Volume gesture ended");return; }
        var watch=Stopwatch.StartNew();int previous=-1;
        do {
            PointerPoint point;GetCursorPos(out point);int volume=Math.Max(0,Math.Min(100,(int)Math.Round((point.x-barLeft)*100.0/barWidth)));
            if(volume!=previous) { GestureBatch(new[]{"!CommandMeasure "+(dock>0?"NowPlaying_Module":"Module")+" "+Quote("SetVolume("+volume+")")+" "+Quote(dock>0?GestureConfig(DockName(dock)):"PixelDeck\\Modules\\NowPlaying")});previous=volume; }
            Thread.Sleep(60);
        } while(GetAsyncKeyState(1)<0 && watch.ElapsedMilliseconds<20000);
        Say("OK","Volume set");
    }
}
}
