using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace PixelDeckSaver {
    // No cover bitmaps, weather downloads or display-topology changes in this mode.
    // The scoped system request keeps jobs running until input, wake, stop or process exit.
    internal sealed class ScreenOffContext : ApplicationContext {
        readonly EventWaitHandle stopEvent;
        readonly Action<IntPtr, bool> setPower;
        readonly bool automatic;
        readonly PowerWindow window;
        readonly System.Windows.Forms.Timer timer;
        readonly DateTime started = DateTime.UtcNow;
        Native.LastInput input = new Native.LastInput { Size = (uint)Marshal.SizeOf(typeof(Native.LastInput)) };
        bool armed, closing, hotkey;
        WakeGrace wakeGrace;
        readonly System.Diagnostics.Stopwatch wakeClock = new System.Diagnostics.Stopwatch();
        internal ScreenOffContext(EventWaitHandle stopEvent, Action<IntPtr, bool> setPower, bool automatic) {
            this.stopEvent = stopEvent; this.setPower = setPower; this.automatic = automatic;
            window = new PowerWindow();
            if (!Native.GetLastInputInfo(ref input)) { window.Dispose(); throw new InvalidOperationException("Windows could not read the wake input state."); }
            hotkey = Native.RegisterHotKey(window.Handle, 79, 0x4000 | 1 | 2 | 4, (uint)Keys.S);
            if (Native.SetThreadExecutionState(0x80000001) == 0) {
                if (hotkey) Native.UnregisterHotKey(window.Handle, 79);
                window.Dispose(); throw new InvalidOperationException("Windows could not keep background work awake.");
            }
            timer = new System.Windows.Forms.Timer { Interval = 250 };
            SessionPhase.Set("settling");
            timer.Tick += Tick; timer.Start();
        }
        void Tick(object sender, EventArgs args) {
            if (window.StopRequested || (stopEvent != null && stopEvent.WaitOne(0))) { Close(); return; }
            if (!armed) {
                Native.LastInput pendingInput = new Native.LastInput { Size = input.Size };
                if (automatic && Native.GetLastInputInfo(ref pendingInput) && pendingInput.Time != input.Time) { Close(); return; }
                // Let the launch click and pointer settle before requesting standby once.
                if ((DateTime.UtcNow - started).TotalSeconds < 2) return;
                Native.GetLastInputInfo(ref input); wakeGrace = new WakeGrace(input.Time);
                armed = true; window.ResetWake(); wakeClock.Start(); SessionPhase.Set("standby"); setPower(window.Handle, false); return;
            }
            Native.LastInput current = new Native.LastInput { Size = input.Size };
            bool read = Native.GetLastInputInfo(ref current);
            bool inputWake = read && wakeGrace.Observe(current.Time, wakeClock.Elapsed.TotalMilliseconds);
            if (read ? wakeGrace.Protecting : !WakeGrace.Ready(wakeClock.Elapsed.TotalMilliseconds)) {
                // Windows can wake the panel before delivering input to us. Reapply standby
                // only for a new wake/input during this bounded startup grace period.
                // Raw mouse motion alone must not send repeated power commands. A
                // confirmed off/on notification permits one bounded reassertion.
                if (window.Woke && !window.Reasserted) { window.Reasserted=true; window.ResetWake(); setPower(window.Handle, false); }
                if (read) input = current;
                return;
            }
            if (window.Woke || inputWake) Close();
        }
        void Close() {
            if (closing) return; closing = true;
            timer.Stop();
            SessionPhase.Set("waking");
            Native.SetThreadExecutionState(0x80000000);
            if (armed) setPower(window.Handle, true);
            try {System.IO.File.WriteAllText(System.IO.Path.Combine(Program.Home,"screen-power-session.json"),Program.Json.Serialize(new{Utc=DateTime.UtcNow.ToString("o"),StandbyRequested=armed,StandbyRequests=armed?(window.Reasserted?2:1):0,OffNotifications=window.OffCount,WakeNotifications=window.OnCount,ElapsedSeconds=(DateTime.UtcNow-started).TotalSeconds}));}catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
            if (hotkey) Native.UnregisterHotKey(window.Handle, 79);
            window.Dispose(); ExitThread();
        }
        protected override void Dispose(bool disposing) {
            if (disposing) { Close(); timer.Dispose(); }
            base.Dispose(disposing);
        }
        sealed class PowerWindow : NativeWindow, IDisposable {
            static readonly Guid SessionDisplayState = new Guid("2b84c20e-ad23-4ddf-93db-05ffbd7efca5");
            readonly IntPtr notification;
            bool wasOff;
            internal bool StopRequested, Woke, Reasserted;
            internal int OffCount,OnCount;
            internal void ResetWake() { wasOff = false; Woke = false; }
            internal PowerWindow() {
                CreateHandle(new CreateParams { Caption = "PixelDeck Screen Power", Style = unchecked((int)0x80000000) });
                Guid setting = SessionDisplayState;
                notification = RegisterPowerSettingNotification(Handle, ref setting, 0);
            }
            protected override void WndProc(ref Message message) {
                if (message.Msg == 0x312 && message.WParam.ToInt32() == 79) StopRequested = true;
                if (message.Msg == 0x218 && message.WParam.ToInt32() == 0x8013 && message.LParam != IntPtr.Zero) {
                    Guid setting = (Guid)Marshal.PtrToStructure(message.LParam, typeof(Guid));
                    if (setting == SessionDisplayState && Marshal.ReadInt32(message.LParam, 16) == 4) {
                        int state = Marshal.ReadInt32(message.LParam, 20);
                        if (state == 0) {wasOff = true;OffCount++;} else if (wasOff) {Woke = true;OnCount++;}
                    }
                }
                base.WndProc(ref message);
            }
            public void Dispose() {
                if (notification != IntPtr.Zero) UnregisterPowerSettingNotification(notification);
                if (Handle != IntPtr.Zero) DestroyHandle();
            }
            [DllImport("user32.dll", SetLastError = true)] static extern IntPtr RegisterPowerSettingNotification(IntPtr recipient, ref Guid setting, uint flags);
            [DllImport("user32.dll")] static extern bool UnregisterPowerSettingNotification(IntPtr notification);
        }
    }
    internal static class DisplayPower {
        internal static void Set(IntPtr window, bool on) {
            // SC_MONITORPOWER is handled by Windows, independently of workstation locking.
            DefWindowProc(window, 0x112, new IntPtr(0xF170), new IntPtr(on ? -1 : 2));
        }
        [DllImport("user32.dll", EntryPoint = "DefWindowProcW")] static extern IntPtr DefWindowProc(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);
    }
}
