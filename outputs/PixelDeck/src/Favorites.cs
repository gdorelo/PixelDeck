using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using System.Windows.Forms;

namespace PixelDeck {
internal sealed class FavoriteOption {
    internal string key,label,detail;
    internal DeviceChoice device;
    internal ServiceChoice service;
    public override string ToString() { return label+"  /  "+detail; }
}
internal static partial class Program {
    static void CheckApp(ServiceChoice item) {
        if(string.IsNullOrWhiteSpace(item.path) || !Path.IsPathRooted(item.path) || !File.Exists(item.path) || Path.GetExtension(item.path).ToLowerInvariant()!=".exe") throw new InvalidDataException("The app requires an existing absolute .exe path.");
        if(!string.Equals(Path.GetFileNameWithoutExtension(item.path),item.process,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("The app process must match the selected executable.");
    }
    static Process[] AppProcesses(ServiceChoice item) {
        CheckApp(item); var matches=new List<Process>();
        foreach(var process in Process.GetProcessesByName(item.process)) {
            try { if(string.Equals(process.MainModule.FileName,item.path,StringComparison.OrdinalIgnoreCase)) matches.Add(process); else process.Dispose(); }
            catch { process.Dispose(); }
        }
        return matches.ToArray();
    }
    static string ItemState(ServiceChoice item) {
        if(item.kind=="app") { var processes=AppProcesses(item); try { return processes.Length>0?"Running":"Stopped"; } finally { foreach(var process in processes) process.Dispose(); } }
        using(var service=new ServiceController(item.name)) return service.Status.ToString();
    }
    static void ToggleApp(ServiceChoice item) {
        var processes=AppProcesses(item);
        try {
            if(processes.Length==0) {
                using(var started=Process.Start(new ProcessStartInfo {FileName=item.path,WorkingDirectory=Path.GetDirectoryName(item.path),UseShellExecute=true})) {}
                for(int i=0;i<30;i++) { if(ItemState(item)=="Running") { Say("OK",item.label+" started"); return; } Thread.Sleep(250); }
                throw new InvalidOperationException("The app has not appeared yet. Check its status before trying again.");
            }
            foreach(var process in processes) {
                // A normal taskkill requests graceful shutdown; never add /F.
                using(var stop=Process.Start(new ProcessStartInfo {FileName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"taskkill.exe"),Arguments="/PID "+process.Id,UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden,RedirectStandardOutput=true,RedirectStandardError=true})) {
                    if(!stop.WaitForExit(5000) || stop.ExitCode!=0) throw new InvalidOperationException("The app did not accept a normal close request. Exit it from its tray icon.");
                }
                if(!process.WaitForExit(10000)) throw new InvalidOperationException("The app is still closing. It has not been force-stopped.");
            }
            Say("OK",item.label+" stopped");
        } finally { foreach(var process in processes) process.Dispose(); }
    }
    static string TileLabel(string name) {
        string text=name.ToUpperInvariant();
        if(text.Contains("LIBERTY")) return "LIBERTY 5";
        if(text.Contains("ALPHA II") || text.Contains("ALPHA 2")) return "ALPHA II";
        if(text.Contains("M34WQ")) return "M34WQ";
        return name.Length<=18?name:name.Substring(0,18);
    }
    static FavoriteOption DeviceOption(DeviceChoice item,string detail) { return new FavoriteOption {key=item.id,label=item.label,detail=detail,device=new DeviceChoice {id=item.id,label=item.label}}; }
    static FavoriteOption ServiceOption(ServiceChoice item) { return new FavoriteOption {key=item.kind=="app"?"app:"+item.path:"service:"+item.name,label=item.label,detail=item.kind=="app"?"App: "+item.process:"Service: "+item.name,service=item}; }
    static void EditFavoriteList(string target,List<FavoriteOption> items,bool? communications=null) {
        using(var guard=new Mutex(false,"Local\\PixelDeck-Config")) {
            if(!guard.WaitOne(5000)) throw new InvalidOperationException("Another configuration change is being saved.");
            try {
                Settings=Json.Deserialize<Config>(File.ReadAllText(ConfigFile));
                if(communications.HasValue){if(target=="outputs")Settings.switchCommunications=communications.Value;else if(target=="inputs")Settings.switchInputCommunications=communications.Value;}
                if(target=="outputs") Settings.outputs=items.Select(x=>new DeviceChoice {id=x.device.id,label=x.label}).ToArray();
                else if(target=="inputs") Settings.inputs=items.Select(x=>new DeviceChoice {id=x.device.id,label=x.label}).ToArray();
                else Settings.services=items.Select(x=> { x.service.label=x.label; return x.service; }).ToArray();
                SaveSettings();
            } finally { guard.ReleaseMutex(); }
        }
    }
    static void ManageFavorites(string target) {
        if(target!="outputs" && target!="inputs" && target!="services") throw new ArgumentException("Choose outputs, inputs or services.");
        bool owns;
        using(var guard=new Mutex(true,"Local\\PixelDeck-FavoritesDialog",out owns)) {
            if(!owns) throw new InvalidOperationException("A favorites editor is already open.");
            try { FavoritesForm(target); } finally { guard.ReleaseMutex(); }
        }
    }
    static void FavoritesForm(string target) {
        var available=new List<FavoriteOption>(); var selected=new List<FavoriteOption>(); int limit=target=="services"?9:6;
        if(target=="services") {
            foreach(var service in ServiceController.GetServices()) {
                using(service) { available.Add(ServiceOption(new ServiceChoice {name=service.ServiceName,label=TileLabel(service.DisplayName),icon=service.ServiceName.IndexOf("SQL",StringComparison.OrdinalIgnoreCase)>=0?"database":"server"})); }
            }
            string plex=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Plex\\Plex Media Server\\Plex Media Server.exe");
            if(File.Exists(plex)) available.Add(ServiceOption(new ServiceChoice {kind="app",name="Plex Media Server",label="PLEX",icon="plex",path=plex,process="Plex Media Server"}));
            selected.AddRange(Settings.services.Select(ServiceOption));
        } else {
            int flow=target=="outputs"?0:1;
            using(var audio=new Audio()) {
                var devices=audio.List(true).Where(x=>x.flow==flow && x.state!=4).ToArray();
                foreach(var device in devices) available.Add(DeviceOption(new DeviceChoice {label=TileLabel(device.name.Split('(')[0].Trim()),id=device.id},device.name+(device.state==1?"":" (offline)")));
                foreach(var choice in flow==0?Settings.outputs:Settings.inputs) selected.Add(DeviceOption(choice,audio.Name(choice.id)));
            }
        }
        available=available.OrderBy(x=>x.label,StringComparer.CurrentCultureIgnoreCase).ToList();
        using(var form=new Form {Text="PixelDeck / "+target+" favorites",ClientSize=new Size(850,500),StartPosition=FormStartPosition.CenterScreen,MinimumSize=new Size(866,539),MaximumSize=new Size(866,539),BackColor=Color.FromArgb(12,18,24),ForeColor=Color.White,Font=new Font("Segoe UI",9),MaximizeBox=false}) {
            var info=new Label {Left=18,Top=14,Width=810,Height=24,Text="Choose up to "+limit+" favorites. Adding or removing entries does not switch audio or start/stop anything."};
            var availableTitle=new Label {Left=18,Top=42,Width=376,Height=18,Text="Available / search below"};
            var favoritesTitle=new Label {Left=454,Top=42,Width=376,Height=18,Text="Your favorites / display order"};
            var search=new TextBox {Left=18,Top=64,Width=376};
            var source=new ListBox {Left=18,Top=94,Width=376,Height=316,BackColor=Color.FromArgb(22,30,38),ForeColor=Color.White,HorizontalScrollbar=true};
            var chosen=new ListBox {Left=454,Top=64,Width=376,Height=346,BackColor=Color.FromArgb(22,30,38),ForeColor=Color.White,HorizontalScrollbar=true};
            var add=new Button {Text=">",Left=404,Top=124,Width=40,Height=30};
            var remove=new Button {Text="<",Left=404,Top=162,Width=40,Height=30};
            var up=new Button {Text="\u25B2",AccessibleName="Move up",Left=404,Top=230,Width=40,Height=30};
            var down=new Button {Text="\u25BC",AccessibleName="Move down",Left=404,Top=268,Width=40,Height=30};
            var labelPrompt=new Label {Text="Tile label",Left=454,Top=421,Width=70,Height=24};
            var label=new TextBox {Left=527,Top=418,Width=303,MaxLength=18};
            var save=new Button {Text="Save favorites",Left=602,Top=458,Width=118,Height=28};
            var cancel=new Button {Text="Cancel",Left=730,Top=458,Width=100,Height=28,DialogResult=DialogResult.Cancel};
            var addApp=new Button {Text="Add app...",Left=18,Top=458,Width=110,Height=28,Visible=target=="services"};
            var comms=new CheckBox{Text="Also set the communications default",Left=18,Top=460,Width=530,Height=25,Visible=target!="services",Checked=target=="outputs"?Settings.switchCommunications:Settings.switchInputCommunications};form.Controls.Add(comms);
            foreach(var button in new[]{add,remove,up,down,save,cancel,addApp}) { button.BackColor=Color.FromArgb(37,53,62);button.ForeColor=Color.White;button.FlatStyle=FlatStyle.Flat; }
            foreach(var item in selected) chosen.Items.Add(item);
            Action refreshAvailable=()=> { source.BeginUpdate();source.Items.Clear();foreach(var item in available.Where(x=>(x.label+" "+x.detail).IndexOf(search.Text,StringComparison.CurrentCultureIgnoreCase)>=0)) source.Items.Add(item);source.EndUpdate(); };
            refreshAvailable(); search.TextChanged+=(s,e)=>refreshAvailable();
            FavoriteOption editing=null; bool binding=false;
            Action commitLabel=()=> { if(editing!=null && !string.IsNullOrWhiteSpace(label.Text)) editing.label=label.Text.Trim(); };
            chosen.SelectedIndexChanged+=(s,e)=>{ if(binding)return;commitLabel();editing=chosen.SelectedItem as FavoriteOption;label.Text=editing==null?"":editing.label; };
            label.Leave+=(s,e)=>{ commitLabel(); int index=chosen.SelectedIndex;if(index>=0){binding=true;chosen.Items[index]=editing;binding=false;} };
            Action addSelected=()=> { var item=source.SelectedItem as FavoriteOption;if(item==null)return;if(chosen.Items.Cast<FavoriteOption>().Any(x=>x.key==item.key))return;if(chosen.Items.Count>=limit){MessageBox.Show("The maximum is "+limit+" favorites.","PixelDeck");return;}var copy=new FavoriteOption {key=item.key,label=item.label,detail=item.detail,device=item.device,service=item.service};chosen.Items.Add(copy);chosen.SelectedIndex=chosen.Items.Count-1; };
            add.Click+=(s,e)=>addSelected(); source.DoubleClick+=(s,e)=>addSelected();
            remove.Click+=(s,e)=>{ int index=chosen.SelectedIndex;if(index<0)return;editing=null;chosen.Items.RemoveAt(index);if(chosen.Items.Count>0)chosen.SelectedIndex=Math.Min(index,chosen.Items.Count-1);else label.Text=""; };
            Action<int> move=(delta)=>{int index=chosen.SelectedIndex;int next=index+delta;if(index<0 || next<0 || next>=chosen.Items.Count)return;commitLabel();var item=chosen.Items[index];binding=true;chosen.Items.RemoveAt(index);chosen.Items.Insert(next,item);chosen.SelectedIndex=next;binding=false;};
            up.Click+=(s,e)=>move(-1); down.Click+=(s,e)=>move(1);
            addApp.Click+=(s,e)=>{using(var picker=new OpenFileDialog {Title="Choose an app executable",Filter="Applications|*.exe",CheckFileExists=true}) {if(picker.ShowDialog()!=DialogResult.OK)return;var item=ServiceOption(new ServiceChoice {kind="app",path=picker.FileName,process=Path.GetFileNameWithoutExtension(picker.FileName),name=Path.GetFileNameWithoutExtension(picker.FileName),label=TileLabel(Path.GetFileNameWithoutExtension(picker.FileName)),icon="server"});available.Add(item);refreshAvailable();source.SelectedItem=item;addSelected();}};
            save.Click+=(s,e)=>{try{commitLabel();EditFavoriteList(target,chosen.Items.Cast<FavoriteOption>().ToList(),target=="services"?(bool?)null:comms.Checked);Say("OK",target+" favorites saved");form.DialogResult=DialogResult.OK;form.Close();}catch(Exception ex){MessageBox.Show(ex.Message,"PixelDeck");}};
            form.Controls.AddRange(new Control[]{info,availableTitle,favoritesTitle,search,source,chosen,add,remove,up,down,labelPrompt,label,save,cancel,addApp});form.CancelButton=cancel;
            ShowOwnDialog(form);
        }
    }
}
}
