using System;using System.Diagnostics;using System.IO;using System.Threading;using System.Windows.Forms;
namespace PixelDeck {internal static partial class Program {
    internal sealed class DisplayRecoveryTicket {public DisplaySnapshot Before;public long ExpiresUtcTicks;}
    static string DisplayRecoveryCurrent {get{return Path.Combine(StateDir,"display-recovery.current");}}
    static bool CurrentDisplayRecovery(string ticket){try{return File.Exists(DisplayRecoveryCurrent)&&File.ReadAllText(DisplayRecoveryCurrent)==ticket;}catch(IOException){return false;}}
    static void StartDisplayRecovery(DisplaySnapshot before){
        Directory.CreateDirectory(StateDir);string ticket=Guid.NewGuid().ToString("N"),snapshot=Path.Combine(StateDir,ticket+".json");
        File.WriteAllText(snapshot,Json.Serialize(new DisplayRecoveryTicket{Before=before,ExpiresUtcTicks=DateTime.UtcNow.AddSeconds(10).Ticks}));
        File.WriteAllText(DisplayRecoveryCurrent,ticket);
        try{using(var watcher=Process.Start(new ProcessStartInfo{FileName=Application.ExecutablePath,Arguments="watch-display "+ticket,UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden,WorkingDirectory=Root})){if(watcher==null)throw new InvalidOperationException("Could not start display recovery.");}}
        catch{if(CurrentDisplayRecovery(ticket))File.Delete(DisplayRecoveryCurrent);File.Delete(snapshot);throw;}
    }
    // Rising edges count taps. A key already held at startup cannot count, and
    // timeout/cancellation never request a rollback. No keyboard hook is used.
    static bool DisplayEscapeRequested(Func<bool> current,Func<bool> down,Func<long> elapsed,Action pause){
        bool held=down();int presses=0;
        while(elapsed()<10000){
            if(!current())return false;bool next=down();
            if(next&&!held&&++presses==3)return true;
            held=next;pause();
        }
        return false;
    }
    static void WatchDisplay(string ticket){
        if(!System.Text.RegularExpressions.Regex.IsMatch(ticket,"^[a-f0-9]{32}$"))throw new ArgumentException("Invalid recovery ticket.");
        string snapshot=Path.Combine(StateDir,ticket+".json");if(!File.Exists(snapshot))return;
        var state=Json.Deserialize<DisplayRecoveryTicket>(File.ReadAllText(snapshot));
        long age=10000-Math.Max(0,Math.Min(10000,(state.ExpiresUtcTicks-DateTime.UtcNow.Ticks)/TimeSpan.TicksPerMillisecond));var watch=Stopwatch.StartNew();
        try{
            bool undo=DisplayEscapeRequested(()=>CurrentDisplayRecovery(ticket),()=>Native.GetAsyncKeyState(27)<0,()=>age+watch.ElapsedMilliseconds,()=>Thread.Sleep(25));
            using(var guard=new Mutex(false,"Local\\PixelDeck-Displays")){
                bool acquired;try{acquired=guard.WaitOne(3000);}catch(AbandonedMutexException){acquired=true;}if(!acquired)return;
                try{if(CurrentDisplayRecovery(ticket)){try{if(undo){Displays.Apply(state.Before);Say("OK","Previous display layout restored");}}finally{File.Delete(DisplayRecoveryCurrent);}}}
                finally{guard.ReleaseMutex();}
            }
        }finally{if(File.Exists(snapshot))File.Delete(snapshot);}
    }
}}
