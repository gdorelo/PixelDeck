using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;

namespace PixelDeck {
public sealed class ServiceResult { public bool ok; public string message; }
internal static partial class Program {
    static string ErrorText(Exception error) {
        string message=error.Message;
        for(var inner=error.InnerException;inner!=null;inner=inner.InnerException) if(!message.Contains(inner.Message)) message+=" / "+inner.Message;
        var native=error.GetBaseException() as Win32Exception;
        return message+(native==null?"":" (Windows error "+native.NativeErrorCode+")");
    }
    static void CheckCanStop(ServiceController service) {
        if(!service.CanStop) throw new InvalidOperationException(service.ServiceName+" does not currently accept a stop command.");
        // DependentServices caches these controller objects on its owner.
        // Keep disposable preflight objects separate from the action controller.
        using(var probe=new ServiceController(service.ServiceName,service.MachineName)) {
            var dependents=probe.DependentServices;
            try {
                string running=string.Join(", ",dependents.Where(x=>x.Status!=ServiceControllerStatus.Stopped).Select(x=>x.ServiceName).ToArray());
                if(running.Length>0) throw new InvalidOperationException("Stop the running dependent service(s) first: "+running+". They will not be stopped automatically.");
            } finally { foreach(var item in dependents) item.Dispose(); }
        }
    }
    sealed class ServiceControlHandle:SafeHandleZeroOrMinusOneIsInvalid {
        public ServiceControlHandle():base(true) {}
        protected override bool ReleaseHandle() { return CloseServiceHandle(handle); }
    }
    [StructLayout(LayoutKind.Sequential)] struct ServiceControlStatus {
        public uint type,state,accepted,exitCode,specificExitCode,checkpoint,waitHint;
    }
    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern ServiceControlHandle OpenSCManager(string machine,string database,uint access);
    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern ServiceControlHandle OpenService(ServiceControlHandle manager,string name,uint access);
    [DllImport("advapi32.dll",SetLastError=true)] static extern bool ControlService(ServiceControlHandle service,uint control,out ServiceControlStatus status);
    [DllImport("advapi32.dll",SetLastError=true)] static extern bool CloseServiceHandle(IntPtr handle);
    static void SendServiceStop(ServiceControlHandle handle) {
        ServiceControlStatus status;
        if(!ControlService(handle,1,out status)) throw new InvalidOperationException("Windows could not stop the selected service.",new Win32Exception(Marshal.GetLastWin32Error()));
    }
    static void StopServiceOnly(string name) {
        using(var manager=OpenSCManager(null,null,0x0001)) {
            if(manager.IsInvalid) throw new InvalidOperationException("Windows service manager could not be opened.",new Win32Exception(Marshal.GetLastWin32Error()));
            using(var handle=OpenService(manager,name,0x0020)) {
                if(handle.IsInvalid) throw new InvalidOperationException("Windows could not open the selected service for stopping.",new Win32Exception(Marshal.GetLastWin32Error()));
                // ServiceController.Stop() recursively stops dependencies. The
                // native request targets only this service, and Windows rejects
                // it if a dependent starts after our preflight check.
                SendServiceStop(handle);
            }
        }
    }
    static string ServiceResultFile(string ticket) {
        if(!System.Text.RegularExpressions.Regex.IsMatch(ticket??"","^[a-f0-9]{32}$")) throw new ArgumentException("Invalid service request identifier.");
        string folder=Path.Combine(StateDir,"ServiceResults");Directory.CreateDirectory(folder);
        return Path.Combine(folder,ticket+".json");
    }
    static int ServiceWorker(int index,string target,string expected,string ticket) {
        string file=ServiceResultFile(ticket);
        var result=new ServiceResult();
        try {
            // Elevated ShellExecute processes may have no valid console handle.
            // Service results therefore use a per-request file, not stdout.
            Settings=Json.Deserialize<Config>(File.ReadAllText(ConfigFile));
            if(target!="start" && target!="stop") throw new ArgumentException("Invalid service target.");
            ServiceSet(index,target,expected);
            result.ok=true;result.message=ServiceAt(index).label+(target=="start"?" started":" stopped");
        } catch(Exception error) { result.message=ErrorText(error); }
        string temp=file+".tmp";File.WriteAllText(temp,Json.Serialize(result),new UTF8Encoding(false));File.Move(temp,file);
        return result.ok?0:1;
    }
    static void RunServiceWorker(int index,string target,string identity) {
        string ticket=Guid.NewGuid().ToString("N");string file=ServiceResultFile(ticket);
        Process process;
        try {
            process=Process.Start(new ProcessStartInfo {FileName=Application.ExecutablePath,Arguments="service-worker "+index+" "+target+" "+identity+" "+ticket,Verb="runas",UseShellExecute=true,WindowStyle=ProcessWindowStyle.Hidden,WorkingDirectory=Root});
        } catch(Win32Exception error) {
            if(error.NativeErrorCode==1223) throw new InvalidOperationException("Administrator approval was cancelled. No service command was sent.");
            throw;
        }
        using(process) {
            if(!process.WaitForExit(60000)) throw new System.TimeoutException("Service control is still waiting. Check its state before trying again.");
            if(!File.Exists(file)) throw new InvalidOperationException("The administrator worker returned no result (exit "+process.ExitCode+"). Check Windows Event Viewer before retrying.");
            ServiceResult result;
            try { result=Json.Deserialize<ServiceResult>(File.ReadAllText(file)); } finally { File.Delete(file); }
            if(result==null || !result.ok) throw new InvalidOperationException(result==null?"The service worker returned an invalid result.":result.message);
        }
    }
    static void ServiceCheck(int index) {
        var item=ServiceAt(index);
        if(item.kind=="app") {Say("app",item.label,ItemState(item));return;}
        using(var service=new ServiceController(item.name)) {
            Say("service",item.label,service.ServiceName,service.Status,"administrator="+Admin);
            if(service.Status==ServiceControllerStatus.Running) CheckCanStop(service);
            Say("PASS","Read-only control preflight; no service state changed.");
        }
    }
}
}
