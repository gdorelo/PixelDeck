using System;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;

namespace PixelDeck {
internal static partial class Program {
    static void OpenDictation(string stamp) {
        DateTime when;
        if(!DateTime.TryParseExact(stamp,"yyyyMMdd-HHmmss-ffffff",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out when))
            throw new ArgumentException("Invalid dictation timestamp.");
        string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Whisper Transcripts","Dictations",stamp+".txt");
        if(!File.Exists(file)){MessageBox.Show("The saved transcript is no longer available.",TextEditorTitle);return;}
        using(var single=new Mutex(false,"Local\\PixelDeck-TextFiles")){
            bool acquired;try{acquired=single.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}
            if(!acquired){MessageBox.Show("Close the text editor or picker before opening a transcript.",TextEditorTitle);return;}
            try{ChangeTabs(ReadTextWorkspace(),0,new[]{file});}finally{single.ReleaseMutex();}
        }
        var layout=DockLayout();
        if(LayoutValue(layout,"TextFilesDocked",1)==1)
            DeckCall("Reveal('TextFiles')",DockName(LayoutValue(layout,"TextFilesDock",1)));
        NotifyTextViewer();
    }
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
