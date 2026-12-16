using System;using System.Diagnostics;using System.IO;using System.Runtime.InteropServices;using System.Security.Principal;using System.Threading;using System.Web.Script.Serialization;using Microsoft.Win32;
namespace PixelDeckShared {
    // Called by the suite's existing status poll. No additional resident timer.
    internal static class AutomaticIdle {
        internal sealed class State {public long NotBeforeUtc,LastAttemptUtc;public uint LastInput;public int Attempts;}
        [StructLayout(LayoutKind.Sequential)]struct Input {public uint Size,Time;}
        [DllImport("user32.dll")]static extern bool GetLastInputInfo(ref Input input);
        [DllImport("kernel32.dll")]static extern uint GetTickCount();
        [DllImport("user32.dll")]static extern bool SystemParametersInfo(uint action,uint value,out uint result,uint flags);
        [DllImport("user32.dll")]static extern IntPtr OpenInputDesktop(uint flags,bool inherit,uint access);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool GetUserObjectInformation(IntPtr handle,int index,System.Text.StringBuilder value,int size,out int needed);
        [DllImport("user32.dll")]static extern bool CloseDesktop(IntPtr desktop);
        static readonly JavaScriptSerializer Json=new JavaScriptSerializer();
        static string FileName {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PixelDeckSaver","idle-watch.json");}}
        internal static void Rearm(uint seconds){using(var gate=new Mutex(false,"Local\\PixelDeck-AutomaticIdle")){bool acquired;try{acquired=gate.WaitOne(2000);}catch(AbandonedMutexException){acquired=true;}if(!acquired)throw new IOException("The idle timer is busy; retry the setting.");try{if(seconds==0){if(File.Exists(FileName))File.Delete(FileName);return;}Input input=new Input{Size=8};GetLastInputInfo(ref input);Directory.CreateDirectory(Path.GetDirectoryName(FileName));File.WriteAllText(FileName,Json.Serialize(new State{NotBeforeUtc=DateTime.UtcNow.AddSeconds(seconds).Ticks,LastInput=input.Time}));}finally{gate.ReleaseMutex();}}}
        static bool DesktopUnlocked(){IntPtr desktop=OpenInputDesktop(0,false,1);if(desktop==IntPtr.Zero)return false;try{int needed;var name=new System.Text.StringBuilder(128);return GetUserObjectInformation(desktop,2,name,256,out needed)&&string.Equals(name.ToString(),"Default",StringComparison.OrdinalIgnoreCase);}finally{CloseDesktop(desktop);}}
        internal static bool Due(State state,uint lastInput,uint idleSeconds,uint timeout,long now){
            if(state.LastInput!=lastInput){state.LastInput=lastInput;state.Attempts=0;state.LastAttemptUtc=0;}
            return idleSeconds>=timeout&&now>=state.NotBeforeUtc&&state.Attempts<3&&(state.LastAttemptUtc==0||now-state.LastAttemptUtc>=TimeSpan.FromSeconds(60).Ticks);
        }
        internal static bool Permitted(bool enabled,bool secure,bool ours,bool running,bool unlocked,uint timeout){return enabled&&!secure&&ours&&!running&&unlocked&&timeout>=60;}
        internal static void Check(string executable){
            uint enabled,timeout,running,secure;
            if(!SystemParametersInfo(16,0,out enabled,0)||enabled==0||!SystemParametersInfo(14,0,out timeout,0)||timeout<60)return;
            // A fallback app cannot provide the secure Winlogon desktop. Leave
            // secure savers to Windows rather than weakening an existing lock rule.
            if(!SystemParametersInfo(118,0,out secure,0)||secure!=0)return;
            string selected;using(var key=Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop"))selected=Convert.ToString(key.GetValue("SCRNSAVE.EXE",""));
            if(!string.Equals(selected,Path.ChangeExtension(executable,"scr"),StringComparison.OrdinalIgnoreCase)||!File.Exists(executable))return;
            if(!SystemParametersInfo(114,0,out running,0)||running!=0)return;
            string stop="Local\\PixelDeckSaver.Stop."+WindowsIdentity.GetCurrent().User.Value;
            try{using(var handle=EventWaitHandle.OpenExisting(stop))return;}catch(WaitHandleCannotBeOpenedException){}
            if(!Permitted(enabled!=0,secure!=0,true,false,DesktopUnlocked(),timeout))return;
            Input input=new Input{Size=8};if(!GetLastInputInfo(ref input))return;uint elapsed=unchecked(GetTickCount()-input.Time);if(elapsed>int.MaxValue)return;uint idle=elapsed/1000;
            using(var gate=new Mutex(false,"Local\\PixelDeck-AutomaticIdle")){
                bool acquired;try{acquired=gate.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}if(!acquired)return;
                try{
                    State state;long now=DateTime.UtcNow.Ticks;try{state=File.Exists(FileName)?Json.Deserialize<State>(File.ReadAllText(FileName)):null;}catch(ArgumentException){state=null;}
                    if(state==null){state=new State{NotBeforeUtc=now+TimeSpan.FromSeconds(timeout).Ticks,LastInput=input.Time};Directory.CreateDirectory(Path.GetDirectoryName(FileName));File.WriteAllText(FileName,Json.Serialize(state));return;}
                    int attempts=state.Attempts;
                    bool due=Due(state,input.Time,idle,timeout,now);
                    if(due){state.Attempts++;state.LastAttemptUtc=now;File.WriteAllText(FileName,Json.Serialize(state));using(var launch=Process.Start(new ProcessStartInfo(executable,"/s"){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden})){} }
                    else if(attempts!=state.Attempts)File.WriteAllText(FileName,Json.Serialize(state));
                }finally{gate.ReleaseMutex();}
            }
        }
    }
}
