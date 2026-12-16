using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

// A short-lived, windowless host. Rainmeter launches it directly rather than
// through RunCommand, so closing Rainmeter cannot kill the restart controller.
internal static class RestartWorker {
    [STAThread] static int Main(string[] args) {
        if(args.Length!=1 || (args[0]!="enable" && args[0]!="disable"))return 2;
        try {
            var core=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"PixelDeck.exe"));
            var program=core.GetType("PixelDeck.Program",true);
            var method=program.GetMethod("SwitchCrispWorker",BindingFlags.NonPublic|BindingFlags.Static);
            if(method==null)throw new MissingMethodException("The Pixel Deck restart helper and Core must be updated together.");
            method.Invoke(null,new object[]{args[0]=="enable"});
            return 0;
        } catch(Exception error) {
            var invoked=error as TargetInvocationException;
            if(invoked!=null && invoked.InnerException!=null)error=invoked.InnerException;
            MessageBox.Show("Pixel rendering could not finish.\n\n"+error.Message,"Pixel Deck",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return 1;
        }
    }
}
