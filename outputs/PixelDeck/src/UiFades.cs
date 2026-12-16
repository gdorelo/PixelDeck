using System;using System.Diagnostics;using System.Drawing;using System.Windows.Forms;
namespace PixelDeckUi {
internal static class UiFades {
    internal static void Attach(Button button,Color normal,Color over,Color border,Color accent){
        var timer=new Timer{Interval=16};Color from=normal,to=normal,fromBorder=border,toBorder=border;var watch=new Stopwatch();double duration=140;
        button.FlatAppearance.MouseOverBackColor=normal;button.FlatAppearance.MouseDownBackColor=over;
        Action<bool> start=inside=>{from=button.BackColor;to=inside?over:normal;fromBorder=button.FlatAppearance.BorderColor;toBorder=inside?accent:border;duration=inside?140:110;watch.Restart();timer.Start();};
        button.MouseEnter+=(s,e)=>start(true);button.MouseLeave+=(s,e)=>start(false);button.Disposed+=(s,e)=>timer.Dispose();
        timer.Tick+=(s,e)=>{double t=Math.Min(1,watch.Elapsed.TotalMilliseconds/duration);double p=1-Math.Pow(1-t,3);button.BackColor=Blend(from,to,p);button.FlatAppearance.BorderColor=Blend(fromBorder,toBorder,p);if(t>=1)timer.Stop();};
    }
    static Color Blend(Color a,Color b,double p){return Color.FromArgb((int)(a.R+(b.R-a.R)*p),(int)(a.G+(b.G-a.G)*p),(int)(a.B+(b.B-a.B)*p));}
}
}
