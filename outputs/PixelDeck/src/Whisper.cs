using System;
using System.IO;
using System.Diagnostics;
using System.Threading;

namespace PixelDeck {
internal static partial class Program {
    static void WhisperAction(string action) {
        if(action=="history"){
            string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Whisper Transcripts");
            if(Directory.Exists(folder))Process.Start(new ProcessStartInfo(folder){UseShellExecute=true});
            return;
        }
        if(action!="dictate" && action!="call" && action!="stop" && action!="file" && action!="copy" && action!="reveal")throw new ArgumentException("Unknown Whisper action.");
        try{
            using(var signal=EventWaitHandle.OpenExisting(@"Local\PixelDeck.Whisper."+action))signal.Set();
        }catch(WaitHandleCannotBeOpenedException){Say("ERROR","Local Whisper is offline.");}
    }
}
}
