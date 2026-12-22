using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace PixelDeck {
public class DeviceChoice { public string label; public string id; }
public class DeviceInfo { public int flow; public string id; public uint state; public string name; public override string ToString() { return name+(state==1?"":" (not connected)"); } }
public class ServiceChoice { public string label; public string name; public string icon; public string kind="service"; public string path; public string process; }
public class ScriptChoice { public string label; public string path; public string arguments = ""; public bool hideWindow = true;public override string ToString(){return label;} }
public class Config {
    public string[] storageDrives=new[]{"C","D"};
    public int schemaVersion=3;
    public bool switchCommunications = false;
    public bool switchInputCommunications = true;
    public DeviceChoice[] outputs = new DeviceChoice[0];
    public DeviceChoice[] inputs = new DeviceChoice[0];
    public ServiceChoice[] services = new ServiceChoice[0];
    public List<ScriptChoice> scripts = new List<ScriptChoice>();
    public string discordPath;
    public bool discordDisconnectConfigured=false;
}
public class DisplaySnapshot { public byte[] paths; public byte[] modes; public int pathCount; public int modeCount; public string capturedUtc; }

internal static partial class Program {
    internal static readonly string Root = AppDomain.CurrentDomain.BaseDirectory;
    internal static readonly string ConfigFile = Path.Combine(Root,"Config.json");
    internal static readonly string StateDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PixelDeck");
    internal static readonly JavaScriptSerializer Json = new JavaScriptSerializer();
    internal static Config Settings;
    static void Say(params object[] fields) { try { Console.WriteLine(string.Join("|", fields.Select(x => Clean(Convert.ToString(x))).ToArray())); } catch(IOException) {} }
    static DialogResult ShowOwnDialog(Form form) {
        StyleDialog(form,CurrentPalette());
        // RunCommand launches the console helper hidden. Explicitly show its own
        // dialog after creation so Windows does not apply that startup flag to it.
        form.TopMost=true;
        form.Shown+=(s,e)=>form.BeginInvoke(new Action(()=>{ Native.ShowWindow(form.Handle,5);form.Activate(); }));
        return form.ShowDialog();
    }
    static string Clean(string value) { return (value ?? "").Replace("|","/").Replace("\r"," ").Replace("\n"," "); }
    static string Identity(string value) { using(var hash=System.Security.Cryptography.SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes((value??"").ToUpperInvariant()))).Replace("-","").Substring(0,16).ToLowerInvariant(); }
    static string ServiceIdentity(ServiceChoice item) { return Identity(item.kind+"|"+item.name+"|"+item.path); }
    internal static string Quote(string arg) {
        var quoted=new StringBuilder("\""); int slashes=0;
        foreach(char c in arg??"") { if(c=='\\') { slashes++; continue; } if(c=='\"') quoted.Append('\\',slashes*2+1).Append(c); else quoted.Append('\\',slashes).Append(c); slashes=0; }
        return quoted.Append('\\',slashes*2).Append('"').ToString();
    }
    internal static void SaveSettings() { string temp=ConfigFile+"."+Guid.NewGuid().ToString("N")+".tmp"; File.WriteAllText(temp,Json.Serialize(Settings),new UTF8Encoding(false)); File.Replace(temp,ConfigFile,null); }
    static bool Admin { get { return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator); } }
    [STAThread] static int Main(string[] args) {
        try {
            if(args.Length==5 && args[0]=="service-worker") return ServiceWorker(int.Parse(args[1]),args[2],args[3],args[4]);
            Console.OutputEncoding=new UTF8Encoding(false);
            Application.EnableVisualStyles();
            if(args.Length==0) throw new ArgumentException("Choose status, inventory, validate, audio, service, display, discord, scripts, or configure.");
            Settings=Json.Deserialize<Config>(File.ReadAllText(ConfigFile));
            if(Settings==null || Settings.outputs==null || Settings.inputs==null || Settings.services==null || Settings.outputs.Length>6 || Settings.inputs.Length>6 || Settings.services.Length>9) throw new InvalidDataException("Configuration supports up to 6 outputs, 6 inputs and 9 services/apps.");
            if(Settings.scripts==null) Settings.scripts=new List<ScriptChoice>();
            string cmd=args[0];
            if(cmd=="status") Status();
            else if(cmd=="status-idle") {try{PixelDeckShared.AutomaticIdle.Check(SaverApp);}catch(Exception e){Say("idle-error",e.Message);}Status();}
            else if(cmd=="crisp" && args.Length==2){
                switch(args[1]){
                    case "enable": SwitchCrisp(true); break;
                    case "disable": SwitchCrisp(false); break;
                    case "prepare": PreparePixelImages(); break;
                    case "default": ApplyCrispRendering(true,true); break;
                    case "install-enable": ApplyCrispRendering(true,false); break;
                    default: throw new ArgumentException("Choose crisp enable, disable, prepare or default.");
                }
            }
            else if(cmd=="clock") PixelDeckShared.WorldClocks.Packet();
            else if(cmd=="widget-height" && args.Length==5) DragWidgetHeight(args[1],int.Parse(args[2]),int.Parse(args[3]),int.Parse(args[4]));
            else if(cmd=="whisper" && args.Length==3 && args[1]=="open") OpenDictation(args[2]);
            else if(cmd=="whisper" && args.Length==2) WhisperAction(args[1]);
            else if(cmd=="text-files") TextFilesCommand(args);
            else if(cmd=="spotify") {var p=Process.GetProcessesByName("Spotify").FirstOrDefault(x=>x.MainWindowHandle!=IntPtr.Zero);if(p!=null){Native.ShowWindow(p.MainWindowHandle,9);Native.SetForegroundWindow(p.MainWindowHandle);p.Dispose();}else Process.Start(new ProcessStartInfo("spotify:"){UseShellExecute=true});}
            else if(cmd=="task-manager") Process.Start(new ProcessStartInfo("taskmgr.exe"){UseShellExecute=true});
            else if(cmd=="inventory") Inventory();
            else if(cmd=="validate") Validate();
            else if(cmd=="audio" && (args.Length==3 || args.Length==4)) SwitchAudio(args[1],int.Parse(args[2]),args.Length==4?args[3]:null);
            else if(cmd=="service" && (args.Length==2 || args.Length==3)) ServiceToggle(int.Parse(args[1]),args.Length==3?args[2]:null);
            else if(cmd=="service-set" && (args.Length==3 || args.Length==4)) ServiceSet(int.Parse(args[1]),args[2],args.Length==4?args[3]:null);
            else if(cmd=="service-check" && args.Length==2) ServiceCheck(int.Parse(args[1]));
            else if(cmd=="display" && args.Length==2) DisplayAction(args[1]);
            else if(cmd=="watch-display" && args.Length==2) WatchDisplay(args[1]);
            else if(cmd=="discord" && args.Length==2) Discord(args[1]);
            else if(cmd=="scripts") ScriptMenu(args);
            else if(cmd=="deck-menu") AppearanceMenu(args);
            else if(cmd=="gesture" && args.Length==2) WidgetGesture(args[1]);
            else if(cmd=="select-click" && args.Length==2) SelectionClick(args[1]);
            else if(cmd=="layout-policy" && args.Length==1) LayoutPolicy();
            else if(cmd=="export-text-ink" && args.Length==2) ExportTextInk(args[1]);
            else if(cmd=="ui-size" && args.Length==2) UiSizeChange(int.Parse(args[1]));
            else if(cmd=="dock-setup") SetupDocks(args.Length>1 && args[1]=="reset");
            else if(cmd=="dock-assign" && args.Length==3) AssignWidget(args[1],int.Parse(args[2]));
            else if(cmd=="selection" && args.Length==2) SelectionCommand(args[1]);
            else if(cmd=="place" && args.Length==2) PlaceWidget(args[1]);
            else if(cmd=="script" && args.Length==2) { int index=int.Parse(args[1]); if(index<0 || index>=Settings.scripts.Count) throw new ArgumentOutOfRangeException("index"); LaunchScript(Settings.scripts[index]); }
            else if(cmd=="configure" && args.Length==2) Configure(args[1]);
            else if(cmd=="setup") SetupCommand(args.Skip(1).ToArray());
            else if(cmd=="choose-device" && args.Length==3) ChooseDevice(args[1],int.Parse(args[2]));
            else if(cmd=="manage" && args.Length==2) ManageFavorites(args[1]);
            else if(cmd=="resize" && (args.Length==3 || args.Length==4)) DragResize(int.Parse(args[1]),int.Parse(args[2]),args.Length==4?args[3]:"Deck");
            else if(cmd=="drag-volume" && (args.Length==3 || args.Length==4)) DragVolume(int.Parse(args[1]),int.Parse(args[2]),args.Length==4?(args[3]=="docked"?1:int.Parse(args[3])):0);
            else throw new ArgumentException("Unknown command or invalid arguments.");
            return 0;
        } catch(Exception ex) { Say("ERROR",ErrorText(ex)); return 1; }
    }
    static void Status() {
        UpdateUiMap(true);
        Say("visible",string.Join(",",GestureWindows().Keys.ToArray()));
        using(var audio=new Audio()) {
            DeviceStatus(audio,Settings.outputs,0,"out"); DeviceStatus(audio,Settings.inputs,1,"in");
        }
        for(int i=0;i<Settings.services.Length;i++) {
            var item=Settings.services[i]; string state="Unknown";
            try { state=ItemState(item); } catch(InvalidOperationException) { state="Missing"; } catch(IOException) { state="Missing"; }
            Say("service","svc"+i,state,item.label,item.name,SafeIcon(item.icon),item.kind,ServiceIdentity(item));
        }
        Say("discord",Process.GetProcessesByName("Discord").Length>0?"READY":"OFFLINE");
        var displays=Displays.Capture(); Say("display",displays.pathCount,Displays.PrimaryName(displays));
        Say("ready",DateTime.UtcNow.ToString("o"));
    }
    static string SafeIcon(string icon) { return System.Text.RegularExpressions.Regex.IsMatch(icon ?? "","^[a-z0-9-]+$") ? icon : "server"; }
    static void DeviceStatus(Audio audio,DeviceChoice[] choices,int flow,string prefix) {
        string current=audio.DefaultId(flow,0);
        for(int i=0;i<choices.Length;i++) {
            int state=audio.State(choices[i].id);
            Say("audio",prefix+i,state==1?"connected":"unavailable",choices[i].id==current?"selected":"other",choices[i].label,choices[i].id,audio.Name(choices[i].id),Identity(choices[i].id));
        }
        Say("default",prefix,current,audio.DefaultId(flow,2));
    }
    static void Inventory() {
        using(var audio=new Audio()) { Console.WriteLine(Json.Serialize(new { defaults=new { output=audio.DefaultId(0,0),multimediaOutput=audio.DefaultId(0,1),input=audio.DefaultId(1,0),multimediaInput=audio.DefaultId(1,1),communicationsOutput=audio.DefaultId(0,2),communicationsInput=audio.DefaultId(1,2)},policy=new {outputCommunications=Settings.switchCommunications,inputCommunications=Settings.switchInputCommunications},devices=audio.List() })); }
        var d=Displays.Capture(); Console.WriteLine(Json.Serialize(new { displays=d.pathCount,primary=Displays.PrimaryName(d),pathBytes=d.paths.Length,modeBytes=d.modes.Length }));
    }
    static void Validate() {
        using(var audio=new Audio()) {
            for(int f=0;f<2;f++) { var choices=f==0?Settings.outputs:Settings.inputs;
                foreach(var d in choices) { if(d==null || string.IsNullOrWhiteSpace(d.id) || string.IsNullOrWhiteSpace(d.label)) throw new InvalidDataException("Device requires label and id."); int actualFlow=audio.Flow(d.id); if(actualFlow!=f) throw new InvalidDataException("Device is missing or has the wrong input/output type: "+d.label); Say("device",d.label,audio.State(d.id)==1?"connected":"not connected"); }
            }
        }
        foreach(var s in Settings.services) { if(s.kind=="app") CheckApp(s); Say("service",s.label,ItemState(s)); }
        var baseline=Displays.Capture(); var game=Displays.PrimaryOnly(baseline);
        Displays.Validate(baseline); Displays.Validate(game);
        Say("display","current and primary-only configurations validated",Displays.PrimaryName(baseline));
        foreach(var s in Settings.scripts) { CheckScript(s); Say("script",s.label,"exists"); }
        Say("PASS","No devices, services or display settings changed.");
    }
    static void SwitchAudio(string direction,int index,string expected=null) {
        int flow=direction=="out"?0:direction=="in"?1:-1;
        if(flow<0) throw new ArgumentException("Choose out or in.");
        var choices=flow==0?Settings.outputs:Settings.inputs;
        if(index<0 || index>=choices.Length) throw new ArgumentOutOfRangeException("index");
        if(expected!=null && Identity(choices[index].id)!=expected) throw new InvalidOperationException("Favorites changed. Wait for the tiles to refresh, then retry.");
        using(var audio=new Audio()) {
            string id=choices[index].id; if(audio.State(id)!=1) throw new InvalidOperationException(choices[index].label+" is not connected.");
            if(audio.Flow(id)!=flow) throw new InvalidOperationException("Device type does not match.");
            var previous=new string[]{audio.DefaultId(flow,0),audio.DefaultId(flow,1),audio.DefaultId(flow,2)};
            int roles=(flow==1?Settings.switchInputCommunications:Settings.switchCommunications)?3:2;
            try { for(int r=0;r<roles;r++) audio.SetDefault(id,r); for(int r=0;r<roles;r++) if(audio.DefaultId(flow,r)!=id) throw new InvalidOperationException("Windows did not confirm the device switch."); }
            catch { for(int r=0;r<roles;r++) if(!string.IsNullOrEmpty(previous[r])) { try { audio.SetDefault(previous[r],r); } catch {} } throw; }
        }
        Say("OK",choices[index].label+" selected");
    }
    static ServiceChoice ServiceAt(int index) { if(index<0 || index>=Settings.services.Length) throw new ArgumentOutOfRangeException("index"); var item=Settings.services[index]; if(string.IsNullOrWhiteSpace(item.name) || item.name.IndexOfAny(new[]{'*','?','/','\\'})>=0) throw new InvalidDataException("An exact local service name is required."); return item; }
    static void ServiceToggle(int index,string expected=null) {
        var item=ServiceAt(index); string target;
        if(expected!=null && ServiceIdentity(item)!=expected) throw new InvalidOperationException("Favorites changed. Wait for the tiles to refresh, then retry.");
        if(item.kind=="app") { ToggleApp(item); return; }
        using(var service=new ServiceController(item.name)) { if(service.Status==ServiceControllerStatus.Running) { CheckCanStop(service);target="stop"; } else if(service.Status==ServiceControllerStatus.Stopped) target="start"; else throw new InvalidOperationException(item.label+" is already changing state."); }
        if(Admin) { ServiceSet(index,target,expected); return; }
        RunServiceWorker(index,target,ServiceIdentity(item));
        using(var service=new ServiceController(item.name)) { service.Refresh(); if(service.Status!=(target=="start"?ServiceControllerStatus.Running:ServiceControllerStatus.Stopped)) throw new InvalidOperationException("Service has not reached the requested state."); }
        Say("OK",item.label+(target=="start"?" started":" stopped"));
    }
    static void ServiceSet(int index,string target,string expected=null) {
        if(!Admin) throw new UnauthorizedAccessException("Administrator approval is required to control this service.");
        if(target!="start" && target!="stop") throw new ArgumentException("Invalid service target.");
        var item=ServiceAt(index); bool acquired;
        if(item.kind=="app") throw new InvalidOperationException("Use the app toggle for this favorite.");
        if(expected!=null && ServiceIdentity(item)!=expected) throw new InvalidOperationException("Favorites changed while approval was pending. Refresh and retry.");
        using(var guard=new Mutex(true,"Local\\PixelDeck-Service-"+item.name,out acquired)) {
            if(!acquired) throw new InvalidOperationException("This service already has a pending action.");
            try { using(var service=new ServiceController(item.name)) {
                var desired=target=="start"?ServiceControllerStatus.Running:ServiceControllerStatus.Stopped;
                if(service.Status==desired) { Say("OK",item.label+" already "+desired); return; }
                if(service.Status!=ServiceControllerStatus.Running && service.Status!=ServiceControllerStatus.Stopped) throw new InvalidOperationException("Service is already changing state.");
                if(target=="stop") {
                    CheckCanStop(service);
                    StopServiceOnly(item.name);
                } else service.Start();
                service.WaitForStatus(desired,TimeSpan.FromSeconds(30));
                Say("OK",item.label+" "+desired);
            } } finally { guard.ReleaseMutex(); }
        }
    }
    static string WorkProfile { get { Directory.CreateDirectory(StateDir); return Path.Combine(StateDir,"work-displays.json"); } }
    static void WriteSnapshot(string path,DisplaySnapshot snapshot) { File.WriteAllText(path,Json.Serialize(snapshot)); }
    static DisplaySnapshot ReadSnapshot(string path) { return Json.Deserialize<DisplaySnapshot>(File.ReadAllText(path)); }
    static void DisplayAction(string mode) {
        bool acquired;
        using(var guard=new Mutex(true,"Local\\PixelDeck-Displays",out acquired)) {
            if(!acquired) throw new InvalidOperationException("A display change is already running.");
            try {
                if(mode=="save") { var snapshot=Displays.Capture(); if(snapshot.pathCount<2) throw new InvalidOperationException("Enable your work monitors before saving the work layout."); WriteSnapshot(WorkProfile,snapshot); Say("OK","Work layout saved"); return; }
                var before=Displays.Capture(); DisplaySnapshot target;
                if(mode=="game") { if(before.pathCount==1) { Say("OK","Only the main monitor is already active"); return; } WriteSnapshot(WorkProfile,before); target=Displays.PrimaryOnly(before); }
                else if(mode=="work") { if(!File.Exists(WorkProfile)) throw new InvalidOperationException("No work layout saved. Use Save work layout first."); target=ReadSnapshot(WorkProfile); }
                else throw new ArgumentException("Choose game, work or save.");
                Displays.Validate(target);
                try {
                    Displays.Apply(target);
                    StartDisplayRecovery(before);
                    Say("OK",(mode=="game"?"Main monitor active":"All monitors active")+". Escape 3 times within 10 seconds to undo.");
                } catch { try { Displays.Apply(before); } catch {} throw; }
            } finally { guard.ReleaseMutex(); }
        }
    }
    static void Discord(string action) {
        if(!File.Exists(Settings.discordPath)){var root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Discord");if(Directory.Exists(root))Settings.discordPath=Directory.GetFiles(root,"Discord.exe",SearchOption.AllDirectories).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();}
        if(action=="open") { if(!File.Exists(Settings.discordPath)) throw new FileNotFoundException("Discord is not installed at the configured path."); Process.Start(Settings.discordPath); Say("OK","Discord opened"); return; }
        if(action!="mute" && action!="deafen" && action!="disconnect" && action!="status") throw new ArgumentException("Choose mute, deafen, disconnect, status or open.");
        if(action=="disconnect" && !Settings.discordDisconnectConfigured) { SetupDiscordDisconnect();return; }
        var candidates=Process.GetProcessesByName("Discord").Where(p=>p.MainWindowHandle!=IntPtr.Zero).ToArray();
        if(candidates.Length!=1) throw new InvalidOperationException("Open the Discord window first, then retry.");
        IntPtr window=candidates[0].MainWindowHandle;
        if(!File.Exists(Settings.discordPath) || !string.Equals(Path.GetDirectoryName(candidates[0].MainModule.FileName),Path.GetDirectoryName(Settings.discordPath),StringComparison.OrdinalIgnoreCase)) {
            string actual=candidates[0].MainModule.FileName; if(!actual.StartsWith(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Discord")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Discord window identity could not be verified.");
        }
        if(action!="disconnect") { DiscordVoiceControl(window,action);return; }
        if(Native.GetAsyncKeyState(0x10)<0 || Native.GetAsyncKeyState(0x11)<0 || Native.GetAsyncKeyState(0x12)<0) throw new InvalidOperationException("Release Shift, Ctrl and Alt before using the Discord buttons.");
        // Discord registers voice keybinds globally. Keep focus on the deck;
        // Windows may refuse SetForegroundWindow from a hidden helper.
        Native.Chord(0x7B,0xA1);
        Say("OK","Discord disconnect shortcut sent");
    }
    static void SetupDiscordDisconnect() {
        using(var form=new Form {Text="PixelDeck / Discord disconnect",ClientSize=new Size(500,220),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=Color.FromArgb(12,18,24),ForeColor=Color.White,Font=new Font("Segoe UI",10)}) {
            var info=new Label {Left=20,Top=18,Width=460,Height=126,Text="One-time Discord setup\r\n\r\nSettings > search Keybinds > Add a Keybind\r\nAction: Disconnect from Voice Channel\r\nShortcut: Ctrl + Right Shift + F12\r\n\r\nKeep your existing keybinds. Confirm below once assigned."};
            var open=new Button {Left=20,Top=170,Width=120,Height=30,Text="Open Discord"};
            var ready=new Button {Left=156,Top=170,Width=198,Height=30,Text="I've assigned the shortcut"};
            var cancel=new Button {Left=368,Top=170,Width=112,Height=30,Text="Later",DialogResult=DialogResult.Cancel};
            foreach(var button in new[]{open,ready,cancel}) {button.BackColor=Color.FromArgb(37,53,62);button.ForeColor=Color.White;button.FlatStyle=FlatStyle.Flat;}
            open.Click+=(s,e)=>Discord("open");
            ready.Click+=(s,e)=>{using(var guard=new Mutex(false,"Local\\PixelDeck-Config")){if(!guard.WaitOne(5000))return;try{Settings=Json.Deserialize<Config>(File.ReadAllText(ConfigFile));Settings.discordDisconnectConfigured=true;SaveSettings();}finally{guard.ReleaseMutex();}}form.DialogResult=DialogResult.OK;form.Close();};
            form.Controls.AddRange(new Control[]{info,open,ready,cancel});form.CancelButton=cancel;
            Say("OK",ShowOwnDialog(form)==DialogResult.OK?"Disconnect is ready. Click LEAVE to disconnect.":"Disconnect setup can be completed next time.");
        }
    }
    static void Configure(string target) {
        if(target=="json") { Process.Start(new ProcessStartInfo("notepad.exe",Quote(ConfigFile)) { UseShellExecute=true }); Say("OK","Configuration opened"); }
        else if(target=="services") { Process.Start(new ProcessStartInfo("services.msc") { UseShellExecute=true }); Say("OK","Services opened"); }
        else if(target=="sound") { Process.Start(new ProcessStartInfo("ms-settings:sound") { UseShellExecute=true }); Say("OK","Sound settings opened"); }
        else throw new ArgumentException("Unknown settings page.");
    }
    static void ChooseDevice(string direction,int index) {
        int flow=direction=="out"?0:direction=="in"?1:-1;
        if(flow<0) throw new ArgumentException("Choose out or in.");
        var choices=flow==0?Settings.outputs:Settings.inputs;
        if(index<0 || index>=choices.Length) throw new ArgumentOutOfRangeException("index");
        using(var audio=new Audio())
        using(var form=new Form {Text="Device for "+choices[index].label,ClientSize=new Size(540,140),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}) {
            var label=new Label {Left=16,Top=16,Width=510,Height=20,Text="Choose the device this tile should select. This does not switch audio now."};
            var list=new ComboBox {Left=16,Top=44,Width=508,DropDownStyle=ComboBoxStyle.DropDownList};
            var devices=audio.List().Where(d=>d.flow==flow).OrderBy(d=>d.name).ToArray();
            foreach(var device in devices) list.Items.Add(device);
            for(int i=0;i<devices.Length;i++) if(devices[i].id==choices[index].id) list.SelectedIndex=i;
            var save=new Button {Text="Save tile",Left=312,Top=94,Width=100,DialogResult=DialogResult.OK};
            var cancel=new Button {Text="Cancel",Left=424,Top=94,Width=100,DialogResult=DialogResult.Cancel};
            form.Controls.AddRange(new Control[]{label,list,save,cancel}); form.AcceptButton=save; form.CancelButton=cancel;
            if(ShowOwnDialog(form)==DialogResult.OK && list.SelectedItem!=null) { choices[index].id=((DeviceInfo)list.SelectedItem).id; Program.SaveSettings(); Say("OK",choices[index].label+" now targets "+((DeviceInfo)list.SelectedItem).name); }
        }
    }
    static void CheckScript(ScriptChoice script) {
        if(script==null || string.IsNullOrWhiteSpace(script.path) || !Path.IsPathRooted(script.path) || !File.Exists(script.path)) throw new FileNotFoundException("A script path must be an existing absolute file path.");
        var extension=Path.GetExtension(script.path).ToLowerInvariant(); if(!new[]{".ps1",".cmd",".bat",".exe",".lnk"}.Contains(extension)) throw new InvalidOperationException("Choose a PowerShell script, batch file, application or shortcut.");
    }
    static void LaunchScript(ScriptChoice script) {
        CheckScript(script); string extension=Path.GetExtension(script.path).ToLowerInvariant();
        var info=new ProcessStartInfo { WorkingDirectory=Path.GetDirectoryName(script.path),WindowStyle=script.hideWindow?ProcessWindowStyle.Hidden:ProcessWindowStyle.Normal };
        if(extension==".ps1") {
            string pwsh=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"PowerShell\\7\\pwsh.exe");
            info.FileName=File.Exists(pwsh)?pwsh:Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"WindowsPowerShell\\v1.0\\powershell.exe");
            using(var probe=Process.Start(new ProcessStartInfo {FileName=info.FileName,Arguments="-NoProfile -NonInteractive -Command Get-ExecutionPolicy",UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,WindowStyle=ProcessWindowStyle.Hidden})) {
                if(!probe.WaitForExit(3000)) { probe.Kill(); throw new InvalidOperationException("The PowerShell policy check did not finish."); }
                string policy=probe.StandardOutput.ReadToEnd().Trim();
                if(string.Equals(policy,"Restricted",StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("This PowerShell engine blocks .ps1 files. Use a .cmd/.bat launcher; its policy has not been changed.");
            }
            info.Arguments="-NoProfile -File "+Quote(script.path)+" "+(script.arguments??""); info.UseShellExecute=false; info.CreateNoWindow=script.hideWindow;
        }
        else { info.FileName=script.path; info.Arguments=script.arguments??""; info.UseShellExecute=true; }
        Process.Start(info); Say("OK","Launched "+script.label);
    }
    static void ScriptMenu(string[] args) {
        ScriptChoice chosen=null; string command=null;
        using(var dpi=new WindowDpiScope()) {
        var anchor=ScriptMenuAnchor(args);
        var start=new Point(anchor.Left,anchor.Bottom);
        using(var host=new Form { ShowInTaskbar=false,FormBorderStyle=FormBorderStyle.None,Opacity=0,Width=1,Height=1,StartPosition=FormStartPosition.Manual,Location=start })
        using(var font=PixelMenuFont())
        using(var menu=new ContextMenuStrip()) {
            menu.Font=font;StyleMenu(menu,CurrentPalette());
            foreach(var script in Settings.scripts) { var selected=script;var item=new DeckMenuItem(script.label);item.Click+=(s,e)=>chosen=selected;menu.Items.Add(item); }
            if(Settings.scripts.Count>0) menu.Items.Add(new ToolStripSeparator());
            var add=new DeckMenuItem("Add a script or app...");add.Click+=(s,e)=>command="add";menu.Items.Add(add);
            var edit=new DeckMenuItem("Edit script list...");edit.Click+=(s,e)=>command="edit";menu.Items.Add(edit);
            menu.Closed+=(s,e)=>{ host.BeginInvoke((Action)(()=>host.Close())); };
            // Map the tile through its actual window bounds, so DPI/zoom and
            // movement after clicking cannot offset the menu from the tile.
            host.Shown+=(s,e)=>menu.Show(start);
            menu.Opened+=(s,e)=>menu.Location=MenuPosition(anchor,menu.Size,Screen.FromRectangle(anchor).WorkingArea);
            Application.Run(host);
        }
        }
        if(chosen!=null) LaunchScript(chosen);
        else if(command=="edit") Configure("json");
        else if(command=="add") {
            using(var picker=new OpenFileDialog { Title="Choose a script or app for PixelDeck",Filter="Scripts and apps|*.ps1;*.cmd;*.bat;*.exe;*.lnk",CheckFileExists=true }) {
                if(picker.ShowDialog()==DialogResult.OK) { var script=new ScriptChoice {label=Path.GetFileNameWithoutExtension(picker.FileName),path=picker.FileName,hideWindow=Path.GetExtension(picker.FileName).ToLowerInvariant()!=".exe"}; CheckScript(script); if(Settings.scripts.Any(x=>string.Equals(x.path,script.path,StringComparison.OrdinalIgnoreCase))) { Say("OK","That script is already saved"); return; } Settings.scripts.Add(script); SaveSettings(); Say("OK","Added "+script.label); }
            }
        }
    }
}

internal static class Displays {
    [DllImport("user32.dll")] static extern int GetDisplayConfigBufferSizes(uint flags,out uint paths,out uint modes);
    [DllImport("user32.dll")] static extern int QueryDisplayConfig(uint flags,ref uint paths,IntPtr pathArray,ref uint modes,IntPtr modeArray,IntPtr topology);
    [DllImport("user32.dll")] static extern int SetDisplayConfig(uint paths,IntPtr pathArray,uint modes,IntPtr modeArray,uint flags);
    [DllImport("user32.dll")] static extern int DisplayConfigGetDeviceInfo(IntPtr request);
    internal static DisplaySnapshot Capture() {
        for(int attempt=0;attempt<4;attempt++) {
            uint pc,mc; int result=GetDisplayConfigBufferSizes(2,out pc,out mc); if(result!=0) throw new Win32Exception(result);
            IntPtr p=Marshal.AllocHGlobal((int)pc*72),m=Marshal.AllocHGlobal((int)mc*64);
            try { result=QueryDisplayConfig(2,ref pc,p,ref mc,m,IntPtr.Zero); if(result==122) continue; if(result!=0) throw new Win32Exception(result); var snapshot=new DisplaySnapshot {paths=new byte[pc*72],modes=new byte[mc*64],pathCount=(int)pc,modeCount=(int)mc,capturedUtc=DateTime.UtcNow.ToString("o")}; Marshal.Copy(p,snapshot.paths,0,snapshot.paths.Length); Marshal.Copy(m,snapshot.modes,0,snapshot.modes.Length); return snapshot; }
            finally { Marshal.FreeHGlobal(p); Marshal.FreeHGlobal(m); }
        }
        throw new InvalidOperationException("Display layout kept changing; retry once it settles.");
    }
    static int PrimaryPath(DisplaySnapshot snapshot) {
        var primary=new List<int>();
        for(int i=0;i<snapshot.pathCount;i++) { uint mode=BitConverter.ToUInt32(snapshot.paths,i*72+12); if(mode>=snapshot.modeCount) continue; int offset=(int)mode*64; if(BitConverter.ToUInt32(snapshot.modes,offset)==1 && BitConverter.ToInt32(snapshot.modes,offset+28)==0 && BitConverter.ToInt32(snapshot.modes,offset+32)==0) primary.Add(i); }
        if(primary.Count!=1) throw new InvalidOperationException("A single primary display could not be identified. Extended desktop is required.");
        return primary[0];
    }
    internal static DisplaySnapshot PrimaryOnly(DisplaySnapshot snapshot) { int index=PrimaryPath(snapshot); var result=new DisplaySnapshot {paths=new byte[72],modes=(byte[])snapshot.modes.Clone(),pathCount=1,modeCount=snapshot.modeCount,capturedUtc=DateTime.UtcNow.ToString("o")}; Buffer.BlockCopy(snapshot.paths,index*72,result.paths,0,72); return result; }
    internal static string PrimaryName(DisplaySnapshot snapshot) {
        int path=PrimaryPath(snapshot); byte[] request=new byte[420]; Buffer.BlockCopy(BitConverter.GetBytes(2),0,request,0,4); Buffer.BlockCopy(BitConverter.GetBytes(420),0,request,4,4); Buffer.BlockCopy(snapshot.paths,path*72+20,request,8,12);
        IntPtr pointer=Marshal.AllocHGlobal(420); try { Marshal.Copy(request,0,pointer,420); if(DisplayConfigGetDeviceInfo(pointer)!=0) return "Main monitor"; Marshal.Copy(pointer,request,0,420); string name=Encoding.Unicode.GetString(request,36,128).TrimEnd('\0'); return string.IsNullOrWhiteSpace(name)?"Main monitor":name; } finally { Marshal.FreeHGlobal(pointer); }
    }
    static void Set(DisplaySnapshot snapshot,bool validate) {
        if(snapshot==null || snapshot.pathCount<1 || snapshot.paths==null || snapshot.modes==null || snapshot.paths.Length!=snapshot.pathCount*72 || snapshot.modes.Length!=snapshot.modeCount*64) throw new InvalidDataException("Display profile is invalid.");
        IntPtr p=Marshal.AllocHGlobal(snapshot.paths.Length),m=Marshal.AllocHGlobal(snapshot.modes.Length);
        try { Marshal.Copy(snapshot.paths,0,p,snapshot.paths.Length); Marshal.Copy(snapshot.modes,0,m,snapshot.modes.Length); int result=SetDisplayConfig((uint)snapshot.pathCount,p,(uint)snapshot.modeCount,m,0x20u|(validate?0x40u:0x80u)); if(result!=0) throw new Win32Exception(result,"Windows could not "+(validate?"validate":"apply")+" this display layout ("+result+"). If hardware changed, save a fresh work layout."); } finally { Marshal.FreeHGlobal(p); Marshal.FreeHGlobal(m); }
    }
    internal static void Validate(DisplaySnapshot snapshot) { Set(snapshot,true); }
    internal static void Apply(DisplaySnapshot snapshot) { Set(snapshot,true); Set(snapshot,false); }
}

[ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] internal class DeviceEnumeratorObject {}
[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IDeviceEnumerator {
    [PreserveSig] int EnumAudioEndpoints(int flow,uint mask,out IDeviceCollection devices);
    [PreserveSig] int GetDefaultAudioEndpoint(int flow,int role,out IDevice device);
    [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)]string id,out IDevice device);
    [PreserveSig] int RegisterEndpointNotificationCallback(IntPtr client);
    [PreserveSig] int UnregisterEndpointNotificationCallback(IntPtr client);
}
[ComImport,Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IDeviceCollection { [PreserveSig] int GetCount(out uint count); [PreserveSig] int Item(uint index,out IDevice device); }
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IDevice {
    [PreserveSig] int Activate(ref Guid iid,uint context,IntPtr activation,out IntPtr result);
    [PreserveSig] int OpenPropertyStore(uint access,out IntPtr store);
    [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)]out string id);
    [PreserveSig] int GetState(out uint state);
}
[ComImport,Guid("1BE09788-6894-4089-8586-9A2A6C265AC5"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IEndpoint { [PreserveSig] int GetDataFlow(out int flow); }
[ComImport,Guid("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9")] internal class PolicyObject {}
[ComImport,Guid("F8679F50-850A-41CF-9C72-430F290290C8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] internal interface IPolicy {
    [PreserveSig] int GetMixFormat(string id,IntPtr format);
    [PreserveSig] int GetDeviceFormat(string id,bool defaults,IntPtr format);
    [PreserveSig] int ResetDeviceFormat(string id);
    [PreserveSig] int SetDeviceFormat(string id,IntPtr format,IntPtr mix);
    [PreserveSig] int GetProcessingPeriod(string id,bool defaults,IntPtr period,IntPtr minimum);
    [PreserveSig] int SetProcessingPeriod(string id,IntPtr period);
    [PreserveSig] int GetShareMode(string id,IntPtr mode);
    [PreserveSig] int SetShareMode(string id,IntPtr mode);
    [PreserveSig] int GetPropertyValue(string id,bool effects,IntPtr key,IntPtr value);
    [PreserveSig] int SetPropertyValue(string id,bool effects,IntPtr key,IntPtr value);
    [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)]string id,int role);
    [PreserveSig] int SetEndpointVisibility(string id,bool visible);
}
internal sealed class Audio:IDisposable {
    readonly IDeviceEnumerator enumerator=(IDeviceEnumerator)new DeviceEnumeratorObject();
    internal string DefaultId(int flow,int role) { IDevice device; if(enumerator.GetDefaultAudioEndpoint(flow,role,out device)!=0) return ""; try { string id; Marshal.ThrowExceptionForHR(device.GetId(out id)); return id; } finally { Marshal.ReleaseComObject(device); } }
    internal int State(string id) { IDevice device; if(enumerator.GetDevice(id,out device)!=0) return 0; try { uint state; Marshal.ThrowExceptionForHR(device.GetState(out state)); return (int)state; } finally { Marshal.ReleaseComObject(device); } }
    internal int Flow(string id) { IDevice device; if(enumerator.GetDevice(id,out device)!=0) return -1; try { int flow; Marshal.ThrowExceptionForHR(((IEndpoint)device).GetDataFlow(out flow)); return flow; } finally { Marshal.ReleaseComObject(device); } }
    internal void SetDefault(string id,int role) { var policy=(IPolicy)new PolicyObject(); try { Marshal.ThrowExceptionForHR(policy.SetDefaultEndpoint(id,role)); } finally { Marshal.ReleaseComObject(policy); } }
    internal string Name(string id) {
        int flow=Flow(id); if(flow<0) return "Device not found";
        string guid=id.Substring(id.LastIndexOf('{'));
        using(var key=Microsoft.Win32.Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\MMDevices\\Audio\\"+(flow==0?"Render":"Capture")+"\\"+guid+"\\Properties")) {
            if(key==null) return id;
            string friendly=Convert.ToString(key.GetValue("{a45c254e-df1c-4efd-8020-67d146a850e0},14"));
            if(!string.IsNullOrWhiteSpace(friendly)) return friendly;
            string description=Convert.ToString(key.GetValue("{a45c254e-df1c-4efd-8020-67d146a850e0},2"));
            string device=Convert.ToString(key.GetValue("{b3f8fa53-0004-438e-9003-51a46e139bfc},6"));
            return string.IsNullOrWhiteSpace(device)?description:description+" ("+device+")";
        }
    }
    internal DeviceInfo[] List(bool includeUnavailable=false) { var result=new List<DeviceInfo>(); for(int flow=0;flow<2;flow++) { IDeviceCollection collection; Marshal.ThrowExceptionForHR(enumerator.EnumAudioEndpoints(flow,15,out collection)); try { uint count; Marshal.ThrowExceptionForHR(collection.GetCount(out count)); for(uint i=0;i<count;i++) { IDevice device; Marshal.ThrowExceptionForHR(collection.Item(i,out device)); try { string id; uint state; device.GetId(out id); device.GetState(out state); if(includeUnavailable || state==1 || Program.Settings.outputs.Any(x=>x.id==id) || Program.Settings.inputs.Any(x=>x.id==id)) result.Add(new DeviceInfo {flow=flow,id=id,state=state,name=Name(id)}); } finally { Marshal.ReleaseComObject(device); } } } finally { Marshal.ReleaseComObject(collection); } } return result.ToArray(); }
    public void Dispose() { Marshal.ReleaseComObject(enumerator); }
}
internal static class Native {
    [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] internal static extern bool SetForegroundWindow(IntPtr window);
    [DllImport("user32.dll")] internal static extern bool ShowWindow(IntPtr window,int command);
    [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
    [DllImport("user32.dll")] internal static extern short GetAsyncKeyState(int key);
    [StructLayout(LayoutKind.Sequential)] struct Input { public uint type; public InputUnion data; }
    [StructLayout(LayoutKind.Explicit)] struct InputUnion { [FieldOffset(0)] public Keyboard keyboard; [FieldOffset(0)] public Mouse mouse; }
    [StructLayout(LayoutKind.Sequential)] struct Keyboard { public ushort key; public ushort scan; public uint flags; public uint time; public UIntPtr extra; }
    [StructLayout(LayoutKind.Sequential)] struct Mouse { public int x,y; public uint data,flags,time; public UIntPtr extra; }
    [DllImport("user32.dll",SetLastError=true)] static extern uint SendInput(uint count,Input[] inputs,int size);
    internal static void Chord(ushort key,ushort shift=0x10) { ushort[] keys={0x11,shift,key,key,shift,0x11}; var inputs=new Input[6]; for(int i=0;i<6;i++) inputs[i]=new Input {type=1,data=new InputUnion {keyboard=new Keyboard {key=keys[i],flags=i<3?0u:2u}}}; if(SendInput(6,inputs,Marshal.SizeOf(typeof(Input)))!=6) { var release=new Input[3]; for(int i=0;i<3;i++) release[i]=new Input {type=1,data=new InputUnion {keyboard=new Keyboard {key=keys[i],flags=2}}}; SendInput(3,release,Marshal.SizeOf(typeof(Input))); throw new Win32Exception(Marshal.GetLastWin32Error(),"The Discord shortcut could not be sent completely."); } }
}
}
