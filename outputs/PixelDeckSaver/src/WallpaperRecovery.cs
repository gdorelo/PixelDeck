using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace PixelDeckSaver {
    // Bounded wake repair. User closes/replacements win; a relaunch requires a
    // Windows crash event matching the captured process, image and session time.
    internal static class WallpaperRecovery {
        internal sealed class Snapshot {
            public int EnginePid, SessionId, OwnerPid, RendererCount;
            public long EngineStarted, OwnerStarted, CapturedUtc;
            public string Executable, Selection;
            public Dictionary<string,string> WebWallpapers;
        }
        static int WebRenderers(int session) {
            int count=0;
            foreach(string name in new[]{"webwallpaper32","webwallpaper64"})foreach(var p in Process.GetProcessesByName(name))using(p)try{if(p.SessionId==session)count++;}catch(InvalidOperationException){}
            return count;
        }
        static Dictionary<string,object> Selection(string executable) {
            var config=Program.Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(Path.Combine(Path.GetDirectoryName(executable),"config.json")));
            object user,general,selection;
            if(!config.TryGetValue(Environment.UserName,out user))return null;
            var profile=user as Dictionary<string,object>;
            if(profile==null||!profile.TryGetValue("general",out general))return null;
            var settings=general as Dictionary<string,object>;
            return settings!=null&&settings.TryGetValue("wallpaperconfig",out selection)?selection as Dictionary<string,object>:null;
        }
        internal static Snapshot Capture() {
            foreach(string name in new[]{"wallpaper32","wallpaper64"})foreach(var engine in Process.GetProcessesByName(name))using(engine)try {
                if(engine.SessionId!=Process.GetCurrentProcess().SessionId||WebRenderers(engine.SessionId)==0)continue;
                string exe=engine.MainModule.FileName;
                var selection=Selection(exe);object selected;
                if(selection==null||!selection.TryGetValue("selectedwallpapers",out selected))continue;
                var entries=selected as Dictionary<string,object>;if(entries==null)continue;
                var web=new Dictionary<string,string>();
                foreach(var pair in entries){var value=pair.Value as Dictionary<string,object>;object file;
                    if(value==null||!value.TryGetValue("file",out file))continue;
                    string path=file as string;if(string.IsNullOrEmpty(path)||!File.Exists(path))continue;
                    string extension=Path.GetExtension(path).ToLowerInvariant();
                    if(extension==".html"||extension==".htm")web[pair.Key]=path;
                }
                if(web.Count==0)continue;
                using(var owner=Process.GetCurrentProcess())return new Snapshot {EnginePid=engine.Id,SessionId=engine.SessionId,EngineStarted=engine.StartTime.ToUniversalTime().Ticks,Executable=exe,Selection=Program.Json.Serialize(selection),WebWallpapers=web,OwnerPid=owner.Id,OwnerStarted=owner.StartTime.ToUniversalTime().Ticks,CapturedUtc=DateTime.UtcNow.Ticks,RendererCount=WebRenderers(engine.SessionId)};
            }catch(Exception error){if(!(error is IOException||error is System.ComponentModel.Win32Exception||error is InvalidOperationException||error is UnauthorizedAccessException||error is ArgumentException))throw;}
            return null;
        }
        internal static bool SameEngine(Snapshot saved) {
            try{using(var p=Process.GetProcessById(saved.EnginePid))return !p.HasExited&&p.StartTime.ToUniversalTime().Ticks==saved.EngineStarted&&string.Equals(p.MainModule.FileName,saved.Executable,StringComparison.OrdinalIgnoreCase);}
            catch(ArgumentException){return false;}catch(InvalidOperationException){return false;}catch(System.ComponentModel.Win32Exception){return false;}
        }
        internal static bool ShouldRestore(Snapshot saved,int renderers,bool sameEngine,string currentSelection) {
            return saved!=null&&saved.WebWallpapers!=null&&saved.WebWallpapers.Count>0&&renderers<Math.Max(1,saved.RendererCount)&&sameEngine&&SelectionMatches(saved,currentSelection,false);
        }
        static Dictionary<string,string> Files(string selection){var result=new Dictionary<string,string>();if(selection==null)return result;var data=Program.Json.Deserialize<Dictionary<string,object>>(selection);object entries;if(data==null||!data.TryGetValue("selectedwallpapers",out entries))return result;foreach(var pair in (Dictionary<string,object>)entries){var item=pair.Value as Dictionary<string,object>;object file;if(item!=null&&item.TryGetValue("file",out file))result[pair.Key]=Convert.ToString(file).Replace('\\','/');}return result;}
        internal static bool SelectionMatches(Snapshot saved,string current,bool subset){if(current==null)return false;var expected=Files(saved.Selection);var actual=Files(current);if(!subset&&expected.Count!=actual.Count)return false;foreach(var pair in actual){string file;if(!expected.TryGetValue(pair.Key,out file)||!string.Equals(file,pair.Value,StringComparison.OrdinalIgnoreCase))return false;}return expected.Count>0;}
        internal static void AfterExit(Snapshot saved) {
            if(saved==null)return;
            string journal=Path.Combine(Program.Home,"wallpaper-restore."+Guid.NewGuid().ToString("N")+".json");
            try {
                File.WriteAllText(journal,Program.Json.Serialize(saved));
                using(var p=Process.Start(new ProcessStartInfo(Path.Combine(Program.Home,"PixelDeckSaver.exe"),"wallpaper-restore "+Path.GetFileName(journal)){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden})){}
            }catch(IOException){TryDelete(journal);}catch(UnauthorizedAccessException){TryDelete(journal);}catch(System.ComponentModel.Win32Exception){TryDelete(journal);}
        }
        internal static bool CrashMatches(Snapshot saved,string[] fields,DateTime occurredUtc) {
            if(saved==null||fields==null||fields.Length<11||occurredUtc.Ticks<saved.CapturedUtc-TimeSpan.TicksPerSecond||occurredUtc.Ticks>DateTime.UtcNow.AddSeconds(5).Ticks)return false;
            int pid;long started;
            string id=fields[8].Replace("0x","");
            if(!int.TryParse(id,System.Globalization.NumberStyles.HexNumber,System.Globalization.CultureInfo.InvariantCulture,out pid)||pid!=saved.EnginePid||!string.Equals(fields[10],saved.Executable,StringComparison.OrdinalIgnoreCase))return false;
            // Application Error includes the process creation FILETIME. Match it
            // as well, so a recycled PID cannot authorize reopening another app.
            if(fields.Length>9&&long.TryParse(fields[9].Replace("0x",""),System.Globalization.NumberStyles.HexNumber,System.Globalization.CultureInfo.InvariantCulture,out started)) {
                try {if(Math.Abs(DateTime.FromFileTimeUtc(started).Ticks-saved.EngineStarted)>TimeSpan.TicksPerSecond)return false;}catch(ArgumentOutOfRangeException){return false;}
            }else return false;
            return true;
        }
        static bool ConfirmedCrash(Snapshot saved) {
            try{using(var log=new EventLog("Application"))for(int i=log.Entries.Count-1;i>=0;i--){var e=log.Entries[i];if(e.TimeGenerated.ToUniversalTime().Ticks<saved.CapturedUtc-TimeSpan.TicksPerSecond)break;if((e.InstanceId&65535)==1000&&e.Source=="Application Error"&&CrashMatches(saved,e.ReplacementStrings,e.TimeGenerated.ToUniversalTime()))return true;}}
            catch(System.Security.SecurityException){}catch(InvalidOperationException){}
            return false;
        }
        static Process CurrentEngine(int session) {
            foreach(string name in new[]{"wallpaper32","wallpaper64"})foreach(var p in Process.GetProcessesByName(name)){try{if(p.SessionId==session)return p;}catch(InvalidOperationException){}p.Dispose();}return null;
        }
        static void Result(string outcome){try{File.WriteAllText(Path.Combine(Program.Home,"wallpaper-recovery.json"),Program.Json.Serialize(new{Utc=DateTime.UtcNow.ToString("o"),Outcome=outcome}));}catch(IOException){}catch(UnauthorizedAccessException){}}
        internal static void Restore(string name) {
            if(!System.Text.RegularExpressions.Regex.IsMatch(name,@"^wallpaper-restore\.[a-f0-9]{32}\.json$"))throw new ArgumentException("Invalid wallpaper recovery request.");
            string path=Path.Combine(Program.Home,name);
            try {
                var saved=Program.Json.Deserialize<Snapshot>(File.ReadAllText(path));
                // Let the .scr exit so Windows and Wallpaper Engine leave screensaver mode.
                try{using(var owner=Process.GetProcessById(saved.OwnerPid))if(owner.StartTime.ToUniversalTime().Ticks==saved.OwnerStarted&&!owner.WaitForExit(5000))return;}catch(ArgumentException){}
                Thread.Sleep(1800);
                uint running;if(!Native.SystemParametersInfo(114,0,out running,0)||running!=0||Program.IsRunning())return;
                var selection=Selection(saved.Executable);
                if(selection==null||!SelectionMatches(saved,Program.Json.Serialize(selection),false)){Result("selection-changed");return;}
                bool relaunched=false;
                if(!SameEngine(saved)) {
                    using(var replacement=CurrentEngine(saved.SessionId))if(replacement!=null){Result("engine-replaced");return;}
                    // WER may land just after the display wake. Wait briefly, but
                    // never interpret an unexplained/intentional exit as a crash.
                    bool crashed=false;for(int i=0;i<8;i++){if(ConfirmedCrash(saved)){crashed=true;break;}Thread.Sleep(500);}
                    if(!crashed){Result("closed-without-crash");return;}
                    using(var replacement=CurrentEngine(saved.SessionId))if(replacement!=null){Result("engine-replaced");return;}
                    using(var start=Process.Start(new ProcessStartInfo(saved.Executable){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(saved.Executable),WindowStyle=ProcessWindowStyle.Hidden})){}
                    bool found=false;for(int i=0;i<32;i++){Thread.Sleep(250);using(var engine=CurrentEngine(saved.SessionId))if(engine!=null&&string.Equals(engine.MainModule.FileName,saved.Executable,StringComparison.OrdinalIgnoreCase)){saved.EnginePid=engine.Id;saved.EngineStarted=engine.StartTime.ToUniversalTime().Ticks;found=true;break;}}
                    if(!found){Result("crash-relaunch-failed");return;}relaunched=true;Thread.Sleep(2500);
                }else {
                    // Give normal renderer startup a short bounded chance.
                    for(int i=0;i<6&&WebRenderers(saved.SessionId)<Math.Max(1,saved.RendererCount);i++)Thread.Sleep(400);
                    if(WebRenderers(saved.SessionId)>=Math.Max(1,saved.RendererCount)){Result("healthy");return;}
                }
                if(!SameEngine(saved)){Result("engine-replaced");return;}
                if(!SelectionMatches(saved,Program.Json.Serialize(Selection(saved.Executable)),relaunched)){Result("selection-changed");return;}
                foreach(var entry in saved.WebWallpapers){
                    // Recheck before each command so a new profile or user action wins.
                    var current=Selection(saved.Executable);
                    if(!SameEngine(saved)||current==null||!SelectionMatches(saved,Program.Json.Serialize(current),relaunched)){Result("selection-changed");return;}
                    if(!File.Exists(entry.Value)||entry.Value.IndexOf('"')>=0||entry.Key.IndexOf('"')>=0)return;
                    var start=new ProcessStartInfo(saved.Executable,"-control openWallpaper -file \""+entry.Value+"\" -location \""+entry.Key+"\""){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden,WorkingDirectory=Path.GetDirectoryName(saved.Executable)};
                    using(var request=Process.Start(start))if(!request.WaitForExit(3000)||request.ExitCode!=0)return;
                }
                for(int i=0;i<20&&WebRenderers(saved.SessionId)<Math.Max(1,saved.RendererCount);i++)Thread.Sleep(250);
                bool restored=WebRenderers(saved.SessionId)>=Math.Max(1,saved.RendererCount)&&SelectionMatches(saved,Program.Json.Serialize(Selection(saved.Executable)),false);
                Result(restored?(relaunched?"crash-recovered":"renderers-recovered"):"renderers-unavailable");
            }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.ComponentModel.Win32Exception){}catch(InvalidOperationException){}catch(ArgumentException){}
            finally{TryDelete(path);}
        }
        static void TryDelete(string path){try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}}
    }
}
