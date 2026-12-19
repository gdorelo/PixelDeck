using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

namespace PixelDeckSaver {
    internal static class Program {
        internal static readonly string Home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PixelDeckSaver");
        internal static readonly string EventName = "Local\\PixelDeckSaver.Stop." + WindowsIdentity.GetCurrent().User.Value;
        internal static readonly JavaScriptSerializer Json = new JavaScriptSerializer();
        internal static string Executable { get { return Path.Combine(Home, "PixelDeckSaver.scr"); } }

        [STAThread] static int Main(string[] args) {
            try {
                try {Console.SetOut(new StreamWriter(Console.OpenStandardOutput(),new System.Text.UTF8Encoding(false)){AutoFlush=true});}catch(IOException){}
                Directory.CreateDirectory(Home);
                CleanupRetiredImages();
                string command = args.Length == 0 ? "overlay" : args[0].ToLowerInvariant();
                if (command == "stop") { Stop(); return 0; }
                if(command=="wallpaper-restore"&&args.Length==2){WallpaperRecovery.Restore(args[1]);return 0;}
                if(command=="power-watch" && args.Length==2){SecondaryPower.Watch(int.Parse(args[1]));return 0;}
                if(command=="coverage") {
                    if(args.Length!=2||(args[1]!="all"&&args[1]!="main-off"))throw new ArgumentException("Choose All Screens or Main + Others Off.");
                    var saved=LoadSettings();saved.Coverage=args[1];SaveSettings(saved);Stop();PrintStatus();return 0;
                }
                if(command=="weather") {
                    if(args.Length>1 && args[1]!="warm")Cities.Select(args[1]);
                    var weather=new WeatherStore();
                    if(args.Length>2 && args[1]=="warm"){
                        WeatherCity target=Cities.Load().Cities.Find(c=>c.Id==args[2]);if(target==null)throw new ArgumentException("Unknown saved city.");
                        if(!weather.Warm(target))throw new IOException("Weather could not be downloaded.");
                    }else{bool ok=weather.RefreshBlocking();Console.Write(WeatherStore.Packet(Cities.Current(),weather.Data));if(!ok)Console.WriteLine("retry|300");Themes.Notify();}
                    return 0;
                }
                if(command=="cities" && args.Length>1 && args[1]!="manage"){
                    if(args[1]=="list")Console.WriteLine(Json.Serialize(Cities.Load()));
                    else if(args[1]=="search" && args.Length==3)Console.WriteLine(Json.Serialize(Cities.Search(args[2])));
                    else throw new ArgumentException("Choose list, search, or manage cities.");return 0;
                }
                if (command == "export-themes") { Themes.ExportWidget(args[1]); return 0; }
                if(command=="size"){
                    int percent;if(args.Length!=2 || !int.TryParse(args[1],out percent) || (percent!=75 && percent!=100 && percent!=125))throw new ArgumentException("Choose 75, 100 or 125 percent.");
                    SaverSettings settings=LoadSettings();settings.UiSize=percent;SaveSettings(settings);Themes.Notify();return 0;
                }
                if(command=="ui-fit"){
                    if(args.Length!=2 || (args[1]!="on" && args[1]!="off"))throw new ArgumentException("Choose automatic fitting on or off.");
                    SaverSettings settings=LoadSettings();settings.AutoFit1080=args[1]=="on";SaveSettings(settings);Themes.Notify();return 0;
                }
                if (command == "alignment") {
                    if (args.Length != 2 || (args[1]!="left" && args[1]!="center" && args[1]!="right")) throw new ArgumentException("Choose left, center or right.");
                    SaverSettings settings=LoadSettings();settings.Alignment=args[1];SaveSettings(settings);Themes.Notify();PrintStatus();return 0;
                }
                if (command == "theme") {
                    if (args.Length != 2) throw new ArgumentException("Choose a theme.");
                    Theme theme = Themes.Require(args[1]);
                    SaverSettings settings = LoadSettings(); settings.Theme = theme.Id; SaveSettings(settings);
                    Themes.Notify(); PrintStatus(); return 0;
                }
                if (command == "mode") {
                    if (args.Length != 2 || (args[1] != "cover" && args[1] != "off")) throw new ArgumentException("Choose cover or off.");
                    SaverSettings settings = LoadSettings(); settings.Mode = args[1]; SaveSettings(settings);
                    Stop(); PrintStatus(); return 0;
                }
                if (command == "launch" || command == "preview" || command == "off") {
                    string errorFile=Path.Combine(Home,"last-error.txt");if(File.Exists(errorFile))File.Delete(errorFile);
                    string next = command == "preview" ? "demo" : command == "off" || LoadSettings().Mode == "off" ? "off-overlay" : "overlay";
                    Process.Start(new ProcessStartInfo(Path.Combine(Home, "PixelDeckSaver.exe"), next) { UseShellExecute = true, WindowStyle = ProcessWindowStyle.Hidden });
                    PrintStatus(); return 0;
                }
                if (command == "status") { PrintStatus(); return 0; }
                if(command=="idle-status"){try{PixelDeckShared.AutomaticIdle.Check(Path.Combine(Home,"PixelDeckSaver.exe"));}catch(Exception e){Console.WriteLine("idle-error|"+e.Message);}PrintStatus();return 0;}
                if (command == "idle") {
                    if (args.Length < 2) throw new ArgumentException("Choose an idle delay or on/off.");
                    Configure(args[1]); PrintStatus(); return 0;
                }
                if (command.StartsWith("/c") || command == "settings") { OpenWidget(); return 0; }
                Native.SetProcessDpiAwarenessContext(new IntPtr(-4));
                Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
                if(command=="export-weather-icons"){Art.ExportWeatherIcons(args[1]);return 0;}
                if(command=="cities"){
                    using(var dialog=new CitiesDialog())dialog.ShowDialog();
                    var weather=new WeatherStore();weather.RefreshBlocking();Themes.Notify();return 0;
                }
                if (command == "render") {
                    if (args.Length < 2) throw new ArgumentException("Choose a preview PNG path.");
                    var weather = new WeatherStore(); weather.RefreshBlocking();
                    int width = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 1920;
                    int height = args.Length > 3 ? int.Parse(args[3], CultureInfo.InvariantCulture) : 1080;
                    using (var image = new Bitmap(width, height)) using (var graphics = Graphics.FromImage(image)) {
                        Theme theme = args.Length > 4 ? Themes.Require(args[4]) : Themes.Get(LoadSettings().Theme);
                        new Art(theme,LoadSettings().Alignment,LoadSettings().UiSize).DrawScreen(graphics, new Size(width, height), weather.Data, DateTime.Now, false);
                        image.Save(Path.GetFullPath(args[1]), System.Drawing.Imaging.ImageFormat.Png);
                    }
                    Console.WriteLine("Rendered " + width + "x" + height + "; forecast days=" + weather.Data.Days.Length);
                    return 0;
                }
                bool preview = command.StartsWith("/p");
                IntPtr parent = IntPtr.Zero;
                if (preview) {
                    string handle = command.Contains(":") ? command.Substring(command.IndexOf(':') + 1) : args.Length > 1 ? args[1] : "0";
                    long value; if (!long.TryParse(handle, out value) || value == 0 || !Native.IsWindow(new IntPtr(value))) return 0;
                    parent = new IntPtr(value);
                }
                bool overlay = command != "/s" && !preview;
                bool demo = command == "demo";
                bool screensOff = command == "off-overlay" || (command == "/s" && LoadSettings().Mode == "off");
                EventWaitHandle stopEvent = null;
                bool created = false;
                if (!preview) {
                    stopEvent = new EventWaitHandle(false, EventResetMode.ManualReset, EventName, out created);
                    if (!created) {
                        // A second manual launch toggles the cover off. An idle trigger never toggles it.
                        if (overlay) stopEvent.Set();
                        stopEvent.Dispose(); return 0;
                    }
                }
                var wallpaper = preview || demo ? null : WallpaperRecovery.Capture(screensOff);
                try {
                    if(!screensOff)SessionPhase.Set("cover");
                    using (stopEvent) using (ApplicationContext context = screensOff
                        ? (ApplicationContext)new ScreenOffContext(stopEvent, DisplayPower.Set, !overlay)
                        : new SaverContext(overlay, parent, stopEvent, demo ? 8 : 0)) Application.Run(context);
                } finally { SessionPhase.Clear(); WallpaperRecovery.AfterExit(wallpaper); }
                return 0;
            } catch (Exception error) {
                Console.WriteLine("Error|" + error.Message.Replace('\r', ' ').Replace('\n', ' '));
                try { File.WriteAllText(Path.Combine(Home, "last-error.txt"), DateTime.Now.ToString("s") + " " + error.Message); } catch { }
                return 1;
            }
        }
        static void Stop() { try { using (var handle = EventWaitHandle.OpenExisting(EventName)) handle.Set(); } catch (WaitHandleCannotBeOpenedException) { } }
        static void CleanupRetiredImages() {
            foreach(string path in Directory.GetFiles(Home,"PixelDeckSaver.retired.*")){
                var match=System.Text.RegularExpressions.Regex.Match(Path.GetFileName(path),@"^PixelDeckSaver\.retired\.(\d+)\.[a-f0-9]{32}\.(exe|scr)$");if(!match.Success || (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)continue;
                int pid;if(!int.TryParse(match.Groups[1].Value,out pid))continue;
                try{using(var process=Process.GetProcessById(pid))if(!process.HasExited)continue;}catch(ArgumentException){}
                try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
        internal static bool IsRunning() { try { using (EventWaitHandle.OpenExisting(EventName)) return true; } catch (WaitHandleCannotBeOpenedException) { return false; } }
        internal static SaverSettings LoadSettings() {
            string path = Path.Combine(Home, "Settings.json");
            return File.Exists(path) ? Json.Deserialize<SaverSettings>(File.ReadAllText(path)) : new SaverSettings();
        }
        internal static void SaveSettings(SaverSettings settings) {
            string path = Path.Combine(Home, "Settings.json"), temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(temporary, Json.Serialize(settings));
            if (File.Exists(path)) File.Replace(temporary, path, null); else File.Move(temporary, path);
        }
        internal static void OpenWidget() {
            string rainmeter = FindRainmeter();
            string layout=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"Rainmeter","Skins","PixelDeck","@Resources","Layout.inc");
            if(File.Exists(layout)){
                string text=File.ReadAllText(layout);
                if(System.Text.RegularExpressions.Regex.IsMatch(text,@"(?m)^ScreenModesDocked=1\s*$")){
                    string ini=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"Rainmeter","Rainmeter.ini");string native=File.Exists(ini)?File.ReadAllText(ini):"";
                    bool active=System.Text.RegularExpressions.Regex.IsMatch(native,@"(?ms)^\[PixelDeck\]\r?\n(?:(?!^\[).)*?^Active=[1-9]");
                    string command=(active?"":"[!ActivateConfig \"PixelDeck\" \"PixelDeck.ini\"]")+"[!CommandMeasure Dashboard \"ShowScreenModes()\" \"PixelDeck\"]";
                    Process.Start(new ProcessStartInfo(rainmeter,command){UseShellExecute=false,CreateNoWindow=true});return;
                }
            }
            Process.Start(new ProcessStartInfo(rainmeter, "!ActivateConfig \"PixelDeckSaver\" \"Saver.ini\"") { UseShellExecute = false, CreateNoWindow = true });
        }
        static string FindRainmeter() {
            foreach (var process in Process.GetProcessesByName("Rainmeter")) using (process) { try { return process.MainModule.FileName; } catch { } }
            throw new InvalidOperationException("Start Rainmeter to open the screensaver widget.");
        }
        internal static void Configure(string value) {
            SaverSettings settings = LoadSettings();
            using (var key = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop", true)) {
                if (!settings.CapturedPrevious) {
                    settings.PreviousSaver = Convert.ToString(key.GetValue("SCRNSAVE.EXE", ""));
                    settings.PreviousActive = Convert.ToString(key.GetValue("ScreenSaveActive", ""));
                    settings.PreviousTimeout = Convert.ToString(key.GetValue("ScreenSaveTimeOut", ""));
                    settings.CapturedPrevious = true;
                }
                bool enabled = value != "off";
                int minutes;
                if (int.TryParse(value, out minutes)) {
                    if (minutes < 1 || minutes > 120) throw new ArgumentException("Choose between 1 and 120 minutes.");
                    uint active;Native.SystemParametersInfo(16,0,out active,0);enabled=active!=0&&string.Equals(Convert.ToString(key.GetValue("SCRNSAVE.EXE","")),Executable,StringComparison.OrdinalIgnoreCase);
                    settings.Minutes = minutes;
                } else if (value != "off" && value != "on") throw new ArgumentException("Choose minutes, on, or off.");
                if (!File.Exists(Executable)) throw new FileNotFoundException("Install PixelDeckSaver before enabling the idle timer.");
                // ScreenSaverIsSecure and all sleep/lock settings are deliberately preserved.
                key.SetValue("SCRNSAVE.EXE", Executable, RegistryValueKind.String);
                if (!Native.SystemParametersInfo(15, (uint)(settings.Minutes * 60), IntPtr.Zero, 3)) throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                if (!Native.SystemParametersInfo(17, enabled ? 1u : 0u, IntPtr.Zero, 3)) throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
            }
            SaveSettings(settings);
            uint isActive;Native.SystemParametersInfo(16,0,out isActive,0);PixelDeckShared.AutomaticIdle.Rearm(isActive==0?0u:(uint)(settings.Minutes*60));
        }
        static void PrintStatus() {
            uint active, timeout;
            Native.SystemParametersInfo(16, 0, out active, 0); Native.SystemParametersInfo(14, 0, out timeout, 0);
            string selected; using (var key = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop")) selected = Convert.ToString(key.GetValue("SCRNSAVE.EXE", ""));
            bool ours = string.Equals(Path.GetFullPath(string.IsNullOrEmpty(selected) ? "." : selected.Trim('"')), Executable, StringComparison.OrdinalIgnoreCase);
            SaverSettings settings = LoadSettings();
            bool running=IsRunning();string error="",errorFile=Path.Combine(Home,"last-error.txt");
            if(!running&&File.Exists(errorFile)&&(DateTime.UtcNow-File.GetLastWriteTimeUtc(errorFile)).TotalMinutes<2)error=File.ReadAllText(errorFile).Replace('|','/').Replace('\r',' ').Replace('\n',' ');
            Console.WriteLine("status|" + (ours && active != 0 ? "1" : "0") + "|" + Math.Max(1, timeout / 60) + "|" + (running ? "1" : "0") + "|" + settings.Mode + "|" + Themes.Get(settings.Theme).Id+"|"+(settings.Coverage=="main-off"?"main-off":"all")+"|"+error+"|"+(running?SessionPhase.Read():"idle"));
        }
    }
    internal sealed class SaverSettings {
        public int Minutes = 15;
        public string Mode = "cover";
        public string Coverage="all";
        public string Theme = "space-moss";
        public string Alignment = "left";
        public int UiSize=100;
        public bool AutoFit1080=true;
        public bool CapturedPrevious;
        public string PreviousSaver, PreviousActive, PreviousTimeout;
    }
    internal static class Native {
        [DllImport("user32.dll")] internal static extern bool SetProcessDpiAwarenessContext(IntPtr context);
        [DllImport("user32.dll", SetLastError = true)] internal static extern bool SystemParametersInfo(uint action, uint parameter, IntPtr value, uint flags);
        [DllImport("user32.dll", SetLastError = true)] internal static extern bool SystemParametersInfo(uint action, uint parameter, out uint value, uint flags);
        [DllImport("user32.dll")] internal static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);
        [DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr window, int id);
        [DllImport("user32.dll")] internal static extern bool SetLayeredWindowAttributes(IntPtr window, uint color, byte alpha, uint flags);
        [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr window);
        [DllImport("user32.dll")] internal static extern IntPtr SetParent(IntPtr window, IntPtr parent);
        [DllImport("user32.dll")] internal static extern bool GetClientRect(IntPtr window, out Rect rect);
        [DllImport("user32.dll")] internal static extern bool GetLastInputInfo(ref LastInput info);
        [DllImport("kernel32.dll", SetLastError = true)] internal static extern uint SetThreadExecutionState(uint flags);
        [StructLayout(LayoutKind.Sequential)] internal struct LastInput { public uint Size, Time; }
        [StructLayout(LayoutKind.Sequential)] internal struct Rect { public int Left, Top, Right, Bottom; }
    }
}
