using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace PixelDeck {
internal static partial class Program {
    // Rainmeter owns the layout. This surface exists only while the preview is visible.
    sealed class ReaderSurface : Window {
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int w,int h,uint flags);
        readonly TextBox body=new TextBox {
            IsReadOnly=true,IsReadOnlyCaretVisible=true,IsUndoEnabled=false,AcceptsReturn=true,
            TextWrapping=TextWrapping.Wrap,BorderThickness=new Thickness(0),Padding=new Thickness(3,2,9,4),
            Background=Brushes.Transparent,FontFamily=new FontFamily("Consolas"),
            VerticalScrollBarVisibility=ScrollBarVisibility.Hidden,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled
        };
        readonly Border thumb=new Border {Width=3,HorizontalAlignment=HorizontalAlignment.Right,
            VerticalAlignment=VerticalAlignment.Top,IsHitTestVisible=false,Opacity=.7};
        readonly DispatcherTimer pulse=new DispatcherTimer(),wheel=new DispatcherTimer();
        readonly IntPtr host;
        readonly string config,measure,signal;
        readonly System.Collections.Generic.Dictionary<string,double> offsets=new System.Collections.Generic.Dictionary<string,double>();
        IntPtr hwnd;
        int[] frame;
        string shown,theme;
        int version=-1;
        double goal;
        int framesLeft;
        DateTime checkedAt,themeAt,modified;
        System.Drawing.Rectangle previous;
        static SolidColorBrush Paint(string rgb,byte alpha) {
            var c=DeckPalette.ColorOf(rgb);
            return new SolidColorBrush(Color.FromArgb(alpha,c.R,c.G,c.B));
        }
        internal ReaderSurface(IntPtr handle,string owner,int dock,string path) {
            host=handle;config=GestureConfig(owner);measure=dock==0?"Module":"TextFiles_Module";signal=path;
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;ShowActivated=false;
            AllowsTransparency=true;ShowInTaskbar=false;Background=new SolidColorBrush(Color.FromArgb(1,0,0,0));
            Title="Pixel Deck | Reader";Width=1;Height=1;
            var grid=new Grid();grid.Children.Add(body);grid.Children.Add(thumb);Content=grid;
            TextOptions.SetTextFormattingMode(body,TextFormattingMode.Display);
            body.AddHandler(ScrollViewer.ScrollChangedEvent,new ScrollChangedEventHandler((s,e)=>UpdateThumb()));
            body.PreviewMouseDown+=(s,e)=>wheel.Stop();
            body.PreviewKeyDown+=(s,e)=>wheel.Stop();
            MouseEnter+=(s,e)=>Hover(1);MouseLeave+=(s,e)=>Hover(0);
            wheel.Interval=TimeSpan.FromMilliseconds(16);
            wheel.Tick+=(s,e)=>{
                double delta=goal-body.VerticalOffset;
                double old=body.VerticalOffset;
                body.ScrollToVerticalOffset(Math.Abs(delta)<1?goal:old+delta*.36);
                if(Math.Abs(delta)<1 || --framesLeft<=0)wheel.Stop();
            };
            pulse.Interval=TimeSpan.FromMilliseconds(50);
            pulse.Tick+=(s,e)=>Sync();
            Closed+=(s,e)=>{pulse.Stop();wheel.Stop();};
            var interop=new WindowInteropHelper(this){Owner=host};
            hwnd=interop.EnsureHandle();
            HwndSource.FromHwnd(hwnd).AddHook(WheelMessage);
        }
        // Accept wheel input even when another application has keyboard focus.
        IntPtr WheelMessage(IntPtr window,int message,IntPtr wParam,IntPtr lParam,ref bool handled){
            if(message==0x020A){
                Scroll(unchecked((short)(wParam.ToInt64()>>16)));
                handled=true;
            }
            return IntPtr.Zero;
        }
        void Hover(int value) {
            try{GestureBatch(new[]{"!CommandMeasure "+measure+" "+Quote("ReaderHover("+value+")")+" "+Quote(config)});}
            catch(InvalidOperationException){}
        }
        void UpdateThumb(){
            double h=body.ViewportHeight,extent=body.ExtentHeight;
            if(h<=0||extent<=h+1){thumb.Visibility=Visibility.Hidden;return;}
            thumb.Visibility=Visibility.Visible;
            thumb.Height=Math.Min(h,Math.Max(16,h*h/extent));
            thumb.Margin=new Thickness(0,(h-thumb.Height)*body.VerticalOffset/(extent-h),0,0);
        }
        void Scroll(int delta){
            if(!wheel.IsEnabled)goal=body.VerticalOffset;
            goal=Math.Max(0,Math.Min(Math.Max(0,body.ExtentHeight-body.ViewportHeight),goal-delta/120.0*body.FontSize*3.6));
            framesLeft=22;wheel.Start();
        }
        void Document(int index,int revision) {
            var state=ReadTextWorkspace();
            var file=state.Paths.ElementAtOrDefault(index-1);
            if(file==null){Close();return;}
            wheel.Stop();
            if(shown!=null)offsets[shown]=body.VerticalOffset;
            string value;
            try{value=TextDocument.Read(file).Text;}
            catch(IOException){value="Cannot read file. Refresh to retry.";}
            catch(UnauthorizedAccessException){value="File access denied.";}
            shown=file;version=revision;
            body.Text=value.Length==0?"Empty file":value;
            double y;offsets.TryGetValue(file,out y);
            body.UpdateLayout();body.ScrollToVerticalOffset(y);UpdateThumb();
        }
        void Sync(){
            try{
                if(!IsWindowVisible(host)){Close();return;}
                var now=DateTime.UtcNow;
                if(now>=checkedAt){
                    checkedAt=now.AddMilliseconds(GetAsyncKeyState(1)<0?12:80);
                    var write=File.GetLastWriteTimeUtc(signal);
                    if((now-write).TotalSeconds>8){Close();return;}
                    if(write!=modified){
                        var fields=File.ReadAllText(signal).Split('|');
                        if(fields.Length!=8)return;
                        var data=Array.ConvertAll(fields,int.Parse);
                        if(data[0]==0){Close();return;}
                        if(data[0]<1||data[0]>TextTabLimit||data[3]<1||data[3]>4096||data[4]<1||data[4]>8192||data[5]<100||data[5]>12000)return;
                        frame=data;modified=write;
                    }
                }
                if(frame==null)return;
                var bounds=WindowRectangle(host);
                var box=new System.Drawing.Rectangle(bounds.Left+frame[1],bounds.Top+frame[2],frame[3],frame[4]);
                if(box!=previous){
                    SetWindowPos(hwnd,IntPtr.Zero,box.Left,box.Top,box.Width,box.Height,0x14);
                    previous=box;
                }
                double dpi=PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11;
                double size=frame[5]/100.0/dpi;
                if(Math.Abs(body.FontSize-size)>.01)body.FontSize=size;
                if(now>=themeAt){
                    themeAt=now.AddSeconds(2);
                    string id=CurrentTheme();
                    if(theme!=id){
                        var palette=CurrentPalette();
                        body.Foreground=Paint(palette.text,255);body.SelectionBrush=Paint(palette.accent,255);
                        body.SelectionOpacity=.45;body.CaretBrush=Paint(palette.accent,255);
                        thumb.Background=Paint(palette.accent,255);theme=id;
                    }
                }
                if(version!=frame[6])Document(frame[0],frame[6]);
                pulse.Interval=TimeSpan.FromMilliseconds(GetAsyncKeyState(1)<0?16:75);
            }catch(IOException){}catch(FormatException){}catch(OverflowException){}catch(System.ComponentModel.Win32Exception){Close();}
        }
        internal void Run(){
            var loop=new DispatcherFrame();
            Closed+=(s,e)=>loop.Continue=false;
            Show();Native.ShowWindow(hwnd,4);pulse.Start();Sync();
            if(loop.Continue)Dispatcher.PushFrame(loop);
        }
    }
    static void ReadInDock(int dock) {
        if(dock<0||dock>4)return;
        string owner=dock==0?"TextFiles":DockName(dock);
        using(var dpi=new WindowDpiScope())
        using(var gate=new Mutex(false,@"Local\PixelDeck-Reader-"+dock)){
            bool acquired;try{acquired=gate.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}
            if(!acquired)return;
            try{
                GestureWindow window;
                if(GestureWindows().TryGetValue(owner,out window))
                    new ReaderSurface(window.Handle,owner,dock,Path.Combine(StateDir,"Reader"+dock+".frame")).Run();
            }finally{gate.ReleaseMutex();}
        }
    }
}
}
