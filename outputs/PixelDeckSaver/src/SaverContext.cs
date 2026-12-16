using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace PixelDeckSaver {
    internal sealed class SaverContext : ApplicationContext {
        readonly List<SaverForm> forms = new List<SaverForm>();
        readonly System.Windows.Forms.Timer timer;
        readonly WeatherStore weather = new WeatherStore();
        readonly EventWaitHandle stopEvent;
        readonly EventWaitHandle themeChanged;
        Theme theme;
        string alignment;
        int uiSize;
        readonly bool overlay, preview;
        readonly DateTime started = DateTime.UtcNow;
        readonly int duration;
        Native.LastInput initialInput = new Native.LastInput { Size = (uint)Marshal.SizeOf(typeof(Native.LastInput)) };
        readonly System.Diagnostics.Stopwatch wakeClock = System.Diagnostics.Stopwatch.StartNew();
        readonly WakeGrace wakeGrace;
        DateTime painted = DateTime.MinValue;
        bool closing, hotkey;
        readonly SecondaryPower secondaryPower;
        bool secondarySuspended;
        internal SaverContext(bool overlay, IntPtr parent, EventWaitHandle stopEvent, int duration) {
            this.overlay = overlay; this.preview = parent != IntPtr.Zero; this.stopEvent = stopEvent; this.duration = duration;
            themeChanged = new EventWaitHandle(false, EventResetMode.AutoReset, Themes.SignalName(System.Diagnostics.Process.GetCurrentProcess().Id));
            theme = Themes.Get(Program.LoadSettings().Theme);
            alignment = Program.LoadSettings().Alignment;
            uiSize = Program.LoadSettings().UiSize;
            Native.GetLastInputInfo(ref initialInput);
            wakeGrace = new WakeGrace(initialInput.Time);
            if (preview) {
                Native.Rect rect; Native.GetClientRect(parent, out rect);
                forms.Add(new SaverForm(this, new Rectangle(0, 0, rect.Right, rect.Bottom), parent, false));
            } else {
                var settings=Program.LoadSettings();
                foreach(var screen in CoverageScreens(settings.Coverage))forms.Add(new SaverForm(this,screen.Bounds,IntPtr.Zero,overlay));
                if(settings.Coverage=="main-off" && duration==0)secondaryPower=SecondaryPower.Prepare();
            }
            if (overlay) {
                hotkey = Native.RegisterHotKey(forms[0].Handle, 79, 0x4000 | 1 | 2 | 4, (uint)Keys.S);
                if (!hotkey) {
                    foreach (var form in forms) form.Dispose();
                    if(secondaryPower!=null)secondaryPower.Dispose();
                    throw new InvalidOperationException("Ctrl+Alt+Shift+S is already used. The cover was not opened; change that shortcut before trying again.");
                }
            }
            weather.Changed += WeatherChanged;
            if (!preview && Native.SetThreadExecutionState(0x80000003) == 0) {
                if(hotkey)Native.UnregisterHotKey(forms[0].Handle,79);
                foreach(var form in forms)form.Dispose();if(secondaryPower!=null)secondaryPower.Dispose();
                throw new InvalidOperationException("Windows could not keep the screensaver session awake.");
            }
            foreach (var form in forms) form.Show();
            RenderAll();
            wakeClock.Restart();
            timer = new System.Windows.Forms.Timer { Interval = 250 };
            timer.Tick += Tick; timer.Start(); weather.Tick();
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged += DisplayChanged;
        }
        void WeatherChanged() {
            if (closing || forms.Count == 0 || forms[0].IsDisposed) return;
            try { forms[0].BeginInvoke((Action)(() => { if (!closing) RenderAll(); })); } catch (InvalidOperationException) { }
        }
        void RenderAll() { painted = DateTime.Now; WeatherData current = weather.Data; var art = new Art(theme,alignment,uiSize); foreach (var form in forms) form.Render(current, painted, art); }
        void DisplayChanged(object sender, EventArgs e) {
            // Hot-plugging or a layout change ends the cover rather than leaving an orphan on an old screen.
            if (!closing && forms.Count > 0) try { forms[0].BeginInvoke((Action)Close); } catch (InvalidOperationException) { }
        }
        void Tick(object sender, EventArgs e) {
            if (stopEvent != null && stopEvent.WaitOne(0)) { Close(); return; }
            if (themeChanged != null && themeChanged.WaitOne(0)) { var settings=Program.LoadSettings();theme = Themes.Get(settings.Theme);alignment=settings.Alignment;uiSize=settings.UiSize;weather.SelectCurrentCity(true);RenderAll(); }
            if (duration > 0 && (DateTime.UtcNow - started).TotalSeconds >= duration) { Close(); return; }
            if (preview && (forms.Count == 0 || !Native.IsWindow(forms[0].PreviewParent))) { Close(); return; }
            if (!overlay && !preview) {
                Native.LastInput input = new Native.LastInput { Size = initialInput.Size };
                if (Native.GetLastInputInfo(ref input) && wakeGrace.Observe(input.Time, wakeClock.Elapsed.TotalMilliseconds)) { Close(); return; }
            }
            if(secondaryPower!=null&&!secondarySuspended&&(DateTime.UtcNow-started).TotalSeconds>=2){
                secondarySuspended=true;try{secondaryPower.Suspend();}catch(Exception error){FileError(error.Message);Close();return;}
            }
            DateTime minute = DateTime.Now;
            if (minute.Year != painted.Year || minute.DayOfYear != painted.DayOfYear || minute.Hour != painted.Hour || minute.Minute != painted.Minute) {
                RenderAll();
            }
            weather.Tick();
        }
        internal void Close() {
            if (closing) return; closing = true;
            if (timer != null) timer.Stop();
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= DisplayChanged;
            weather.Changed -= WeatherChanged;
            if (hotkey && forms.Count > 0) Native.UnregisterHotKey(forms[0].Handle, 79);
            if(secondaryPower!=null)secondaryPower.Dispose();
            if (!preview) Native.SetThreadExecutionState(0x80000000);
            foreach (var form in forms) { form.AllowClose = true; form.Close(); form.Dispose(); }
            ExitThread();
        }
        internal void InputClose() { if (WakeGrace.Ready(wakeClock.Elapsed.TotalMilliseconds)) Close(); }
        protected override void Dispose(bool disposing) { if (disposing) { Close(); if (timer != null) timer.Dispose(); if (themeChanged != null) themeChanged.Dispose(); } base.Dispose(disposing); }
        internal static Screen[] CoverageScreens(string coverage){return coverage=="main-off"?new[]{Screen.PrimaryScreen}:Screen.AllScreens;}
        static void FileError(string message){System.IO.File.WriteAllText(System.IO.Path.Combine(Program.Home,"last-error.txt"),DateTime.Now.ToString("s")+" "+message);}
    }
    internal sealed class SaverForm : Form {
        readonly SaverContext context;
        readonly bool overlay;
        Bitmap image;
        internal readonly IntPtr PreviewParent;
        internal bool AllowClose;
        internal SaverForm(SaverContext context, Rectangle bounds, IntPtr parent, bool overlay) {
            this.context = context; this.overlay = overlay; PreviewParent = parent;
            AutoScaleMode = AutoScaleMode.None; FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual; Bounds = bounds;
            ShowInTaskbar = false; TopMost = parent == IntPtr.Zero;
            Text = "PixelDeck Screensaver"; BackColor = Color.FromArgb(7, 12, 17);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            // WinForms may park an external-parent child during handle creation. Bind the real
            // Windows preview host after that creation is complete.
            if (parent != IntPtr.Zero) Native.SetParent(Handle, parent);
        }
        protected override bool ShowWithoutActivation { get { return overlay || PreviewParent != IntPtr.Zero; } }
        protected override CreateParams CreateParams {
            get {
                var value = base.CreateParams;
                value.ExStyle |= 0x80; // TOOLWINDOW
                if (overlay || PreviewParent != IntPtr.Zero) value.ExStyle |= 0x08000000; // NOACTIVATE
                if (overlay) value.ExStyle |= 0x80000 | 0x20; // LAYERED + TRANSPARENT: input passes through
                if (PreviewParent != IntPtr.Zero) { value.Style = (value.Style & ~unchecked((int)0x80000000)) | 0x40000000; value.Parent = PreviewParent; }
                return value;
            }
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); if (overlay) Native.SetLayeredWindowAttributes(Handle, 0, 255, 2); }
        internal void Render(WeatherData weather, DateTime time, Art art) {
            if (ClientSize.Width < 1 || ClientSize.Height < 1) return;
            Bitmap next = new Bitmap(ClientSize.Width, ClientSize.Height);
            using (Graphics graphics = Graphics.FromImage(next)) art.DrawScreen(graphics, ClientSize, weather, time, overlay);
            Bitmap old = image; image = next; if (old != null) old.Dispose(); Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e) { if (image != null) e.Graphics.DrawImageUnscaled(image, 0, 0); }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void WndProc(ref Message message) {
            if (message.Msg == 0x312 && message.WParam.ToInt32() == 79) { context.Close(); return; }
            if (message.Msg == 0x21 && (overlay || PreviewParent != IntPtr.Zero)) { message.Result = new IntPtr(3); return; } // MA_NOACTIVATE
            if (!overlay && PreviewParent == IntPtr.Zero && (message.Msg == 0x201 || message.Msg == 0x204 || message.Msg == 0x207 || message.Msg == 0x100)) { context.InputClose(); return; }
            base.WndProc(ref message);
        }
        protected override void OnFormClosing(FormClosingEventArgs e) { base.OnFormClosing(e); if (!AllowClose) context.Close(); }
        protected override void Dispose(bool disposing) { if (disposing && image != null) { image.Dispose(); image = null; } base.Dispose(disposing); }
    }
}
