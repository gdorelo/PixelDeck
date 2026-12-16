using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace PixelDeckSaver {
    internal interface IMonitorPower : IDisposable { string Device {get;} uint Original {get;} bool Set(uint value); }
    internal sealed class PowerJournal { public int Owner;public long Started;public PowerRecord[] Monitors; }
    internal sealed class PowerRecord { public string Device;public uint Value; }
    internal sealed class SecondaryPower : IDisposable {
        readonly List<IMonitorPower> monitors;readonly List<IMonitorPower> changed=new List<IMonitorPower>();
        readonly bool journal;bool disposed,wroteJournal;
        static string JournalPath {get{return Path.Combine(Program.Home,"secondary-power.json");}}
        internal SecondaryPower(List<IMonitorPower> monitors,bool journal){this.monitors=monitors;this.journal=journal;}
        internal static SecondaryPower Prepare(){return new SecondaryPower(PhysicalPower.Open(true,true),true);}
        internal void Suspend(){
            if(journal && monitors.Count>0){
                var records=new List<PowerRecord>();foreach(var m in monitors)if(m.Original==1)records.Add(new PowerRecord{Device=m.Device,Value=m.Original});
                var process=Process.GetCurrentProcess();var entry=new PowerJournal{Owner=process.Id,Started=process.StartTime.ToUniversalTime().Ticks,Monitors=records.ToArray()};
                File.WriteAllText(JournalPath,Program.Json.Serialize(entry));
                wroteJournal=true;
                try{Process.Start(new ProcessStartInfo(Path.Combine(Program.Home,"PixelDeckSaver.exe"),"power-watch "+entry.Owner){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden});}
                catch{File.Delete(JournalPath);throw;}
            }
            try {foreach(var m in monitors)if(m.Original==1){changed.Add(m);if(!m.Set(4))throw new IOException("A secondary monitor did not accept standby. Display power was restored.");}}
            catch{Dispose();throw;}
        }
        static bool Restore(IMonitorPower monitor,uint value){for(int i=0;i<3;i++){if(monitor.Set(value))return true;Thread.Sleep(150);}return false;}
        public void Dispose(){
            if(disposed)return;disposed=true;bool restored=true;
            try{foreach(var m in changed)if(!Restore(m,m.Original))restored=false;}
            finally{foreach(var m in monitors)m.Dispose();}
            if(wroteJournal && restored && File.Exists(JournalPath))File.Delete(JournalPath);
            if(!restored)File.WriteAllText(Path.Combine(Program.Home,"last-error.txt"),DateTime.Now.ToString("s")+" A monitor could not be restored. Use its power button; automatic recovery remains queued.");
        }
        internal static void Watch(int owner){
            if(!File.Exists(JournalPath))return;var entry=Program.Json.Deserialize<PowerJournal>(File.ReadAllText(JournalPath));if(entry.Owner!=owner)return;
            try{using(var process=Process.GetProcessById(owner))if(process.StartTime.ToUniversalTime().Ticks==entry.Started)process.WaitForExit();}catch(ArgumentException){}
            if(!File.Exists(JournalPath))return;var current=Program.Json.Deserialize<PowerJournal>(File.ReadAllText(JournalPath));if(current.Owner!=entry.Owner||current.Started!=entry.Started)return;
            var monitors=PhysicalPower.Open(false,false);bool restored=true;
            try{foreach(var record in entry.Monitors){var m=monitors.Find(p=>p.Device==record.Device);if(m==null||!Restore(m,record.Value))restored=false;}}
            finally{foreach(var m in monitors)m.Dispose();}
            if(restored)File.Delete(JournalPath);
        }
    }
    internal sealed class PhysicalPower : IMonitorPower {
        IntPtr handle;public string Device {get;private set;}public uint Original {get;private set;}
        PhysicalPower(IntPtr handle,string device){this.handle=handle;Device=device;}
        public bool Set(uint value){return SetVCPFeature(handle,0xD6,value);}
        public void Dispose(){if(handle!=IntPtr.Zero){DestroyPhysicalMonitor(handle);handle=IntPtr.Zero;}}
        internal static List<IMonitorPower> Open(bool secondaryOnly,bool readPower){
            var result=new List<IMonitorPower>();Exception failure=null;
            EnumDisplayMonitors(IntPtr.Zero,IntPtr.Zero,delegate(IntPtr h,IntPtr dc,ref Rect rect,IntPtr data){
                try{var info=new Info{Size=Marshal.SizeOf(typeof(Info))};if(!GetMonitorInfo(h,ref info))throw new IOException("Monitor information is unavailable.");if(secondaryOnly&&(info.Flags&1)!=0)return true;
                    uint count;if(!GetNumberOfPhysicalMonitorsFromHMONITOR(h,out count)||count==0)throw new IOException("Individual display power control is unavailable.");
                    var physical=new Monitor[count];if(!GetPhysicalMonitorsFromHMONITOR(h,count,physical))throw new IOException("Individual display power control is unavailable.");
                    foreach(var m in physical)result.Add(new PhysicalPower(m.Handle,info.Name));return true;
                }catch(Exception error){failure=error;return false;}
            },IntPtr.Zero);
            try{if(failure!=null)throw failure;if(readPower)foreach(PhysicalPower m in result){uint type,value,max;if(!GetVCPFeatureAndVCPFeatureReply(m.handle,0xD6,out type,out value,out max))throw new IOException("A secondary display does not expose individual power control. Use All Screens instead.");m.Original=value;}}
            catch{foreach(var m in result)m.Dispose();throw;}
            return result;
        }
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct Monitor{public IntPtr Handle;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string Name;}
        [StructLayout(LayoutKind.Sequential)]struct Rect{public int L,T,R,B;}
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct Info{public int Size;public Rect Monitor,Work;public uint Flags;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string Name;}
        delegate bool Callback(IntPtr monitor,IntPtr dc,ref Rect rect,IntPtr data);
        [DllImport("user32.dll")]static extern bool EnumDisplayMonitors(IntPtr dc,IntPtr clip,Callback callback,IntPtr data);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool GetMonitorInfo(IntPtr h,ref Info info);
        [DllImport("dxva2.dll")]static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr h,out uint count);
        [DllImport("dxva2.dll",CharSet=CharSet.Unicode)]static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr h,uint count,[Out]Monitor[] monitors);
        [DllImport("dxva2.dll")]static extern bool GetVCPFeatureAndVCPFeatureReply(IntPtr h,byte code,out uint type,out uint current,out uint maximum);
        [DllImport("dxva2.dll")]static extern bool SetVCPFeature(IntPtr h,byte code,uint value);
        [DllImport("dxva2.dll")]static extern bool DestroyPhysicalMonitor(IntPtr h);
    }
}
