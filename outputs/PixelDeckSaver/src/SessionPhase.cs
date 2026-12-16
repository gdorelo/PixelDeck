using System;using System.IO;
namespace PixelDeckSaver {
    // A tiny local status surface, written only on transitions, never per frame.
    internal static class SessionPhase {
        static string PathName {get{return Path.Combine(Program.Home,"session-phase.txt");}}
        internal static void Set(string phase){try{File.WriteAllText(PathName,phase);}catch(IOException){}catch(UnauthorizedAccessException){}}
        internal static string Read(){try{return File.ReadAllText(PathName).Trim();}catch(IOException){return "active";}catch(UnauthorizedAccessException){return "active";}}
        internal static void Clear(){try{File.Delete(PathName);}catch(IOException){}catch(UnauthorizedAccessException){}}
    }
}
