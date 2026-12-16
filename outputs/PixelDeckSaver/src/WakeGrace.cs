using System;

namespace PixelDeckSaver {
    // Input observed during startup belongs to the launch gesture, not a later wake.
    internal sealed class WakeGrace {
        internal const int Milliseconds = 2000;
        uint lastInput;
        bool armed;
        internal bool Protecting { get; private set; }
        internal WakeGrace(uint initialInput) { lastInput = initialInput; }
        internal bool Observe(uint input, double elapsedMilliseconds) {
            bool changed = input != lastInput;
            lastInput = input;
            Protecting = elapsedMilliseconds < Milliseconds || !armed;
            armed = elapsedMilliseconds >= Milliseconds;
            return !Protecting && changed;
        }
        internal static bool Ready(double elapsedMilliseconds) { return elapsedMilliseconds >= Milliseconds; }
    }
}
