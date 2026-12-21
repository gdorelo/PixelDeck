using System;using System.Collections.Generic;using System.Drawing;using System.IO;using System.Linq;using System.Runtime.InteropServices;using System.Text.RegularExpressions;using System.Windows.Forms;
namespace PixelDeck {internal static partial class Program {
    static bool IsDock(string name){return name=="Deck" || name=="Dock2" || name=="Dock3" || name=="Dock4";}
    static string DockName(int id){return id==1?"Deck":"Dock"+id;}
    static int DockId(string name){return name=="Deck"?1:int.Parse(name.Substring(4));}
    static string GestureConfig(string name){return name=="Deck"?"PixelDeck":IsDock(name)?"PixelDeck\\Docks\\"+name:name=="ScreenModes"?"PixelDeckSaver":"PixelDeck\\Modules\\"+name;}
    static string GesturePath(string name){string root=Path.GetFullPath(Path.Combine(Root,".."));return name=="Deck"?Path.Combine(root,"PixelDeck.ini"):IsDock(name)?Path.Combine(root,"Docks",name,name+".ini"):name=="ScreenModes"?Path.GetFullPath(Path.Combine(root,"..","PixelDeckSaver","Saver.ini")):Path.Combine(root,"Modules",name,name+".ini");}
    static Dictionary<string,int> DockLayout(){
        string text=null;
        for(int attempt=0;attempt<12;attempt++)try{using(var file=new FileStream(Path.Combine(Root,"Layout.inc"),FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))using(var reader=new StreamReader(file))text=reader.ReadToEnd();break;}
        catch(IOException){if(attempt==11)throw;System.Threading.Thread.Sleep(5*(attempt+1));}
        var result=new Dictionary<string,int>();foreach(Match m in Regex.Matches(text,@"(?m)^(\w+)=(-?\d+)"))result[m.Groups[1].Value]=int.Parse(m.Groups[2].Value);return result;
    }
    static int LayoutValue(Dictionary<string,int> layout,string key,int fallback){int n;return layout.TryGetValue(key,out n)?n:fallback;}
    static void DockWrite(string key,int value){GestureBatch(new[]{"!WriteKeyValue Variables "+Quote(key)+" "+value+" "+Quote(Path.Combine(Root,"Layout.inc"))});}
    static void AssignWidget(string name,int id){
        if(!GestureNames.Contains(name)||IsDock(name)||id<0||id>4)throw new ArgumentException("Choose a widget and dock.");
        var state=DockLayout();if(id>0 && LayoutValue(state,"Dock"+id+"Enabled",id==1?1:0)!=1)throw new InvalidOperationException("That dock is closed.");
        if(id==0)DockWrite(name+"NeedsPlacement",1);else DockWrite(name+"Dock",id);DockWrite(name+"Docked",id==0?0:1);ReflowDocks();
    }
    static void ReflowDocks(){var state=DockLayout();foreach(string n in GestureNames.Where(IsDock))if(LayoutValue(state,"Dock"+DockId(n)+"Enabled",n=="Deck"?1:0)==1)DeckCall("Reflow()",n);}
    static Point DockEdgePoint(Rectangle physicalArea,int id,string side,IntPtr context){
        var r=new WindowBounds{left=physicalArea.Left,top=physicalArea.Top,right=physicalArea.Right,bottom=physicalArea.Bottom};IntPtr monitor=MonitorFromRect(ref r,2);var logical=new GestureMonitorInfo{Size=40};
        using(var dpi=new WindowDpiScope(context)){if(!GetMonitorInfo(monitor,ref logical))throw new InvalidOperationException("Monitor information is unavailable.");}
        double factor=CurrentUiSize()/100.0*FitForMonitor(physicalArea,CurrentAutoFit())*CanvasDpi(context,physicalArea);int width=(int)Math.Ceiling(348*factor);
        return new Point(side=="right"?logical.Work.right-width:logical.Work.left,logical.Work.top);
    }
    static void PlaceDock(string name,int screenIndex,string side){
        if(!IsDock(name) || (side!="left"&&side!="right"))throw new ArgumentException("Choose a dock and monitor edge.");
        using(var dpi=new WindowDpiScope()){
            var screens=Screen.AllScreens.OrderBy(s=>s.Bounds.X).ToArray();if(screenIndex<0||screenIndex>=screens.Length)throw new ArgumentException("That monitor is unavailable.");
            var windows=GestureWindows();GestureWindow window;if(!windows.TryGetValue(name,out window))throw new InvalidOperationException("That dock is not ready.");int id=DockId(name);
            Point point=DockEdgePoint(screens[screenIndex].WorkingArea,id,side,GetWindowDpiAwarenessContext(window.Handle));
            DockWrite("Dock"+id+"X",point.X);DockWrite("Dock"+id+"Y",point.Y);DockWrite("Dock"+id+"Width",348);DockWrite("Dock"+id+"FullHeight",1);
            var map=ReadUiMap();map[name]=FitForMonitor(screens[screenIndex].Bounds,CurrentAutoFit())*CanvasDpi(GetWindowDpiAwarenessContext(window.Handle),screens[screenIndex].Bounds);SaveUiMap(map);
            GestureSend(window.Handle,"[!Move "+point.X+" "+point.Y+" "+Quote(GestureConfig(name))+"]["+GestureCall(name,"Reflow()")+"][!CommandMeasure Scale \"Apply()\" "+Quote(GestureConfig(name))+"]");
        }
    }
    static void SetupDocks(bool reset){
        var state=DockLayout();if(!reset && LayoutValue(state,"DocksVersion",0)>=1)return;
        using(var dpi=new WindowDpiScope()){
            var primary=Screen.PrimaryScreen;var neighbor=Screen.AllScreens.Where(s=>s.Bounds.Left>=primary.Bounds.Right-2).OrderBy(s=>s.Bounds.Left).FirstOrDefault()??Screen.AllScreens.FirstOrDefault(s=>!s.Primary)??primary;
            for(int id=1;id<=4;id++){DockWrite("Dock"+id+"Enabled",id<=2?1:0);DockWrite("Dock"+id+"Width",348);DockWrite("Dock"+id+"Height",64);DockWrite("Dock"+id+"FullHeight",1);DockWrite("Dock"+id+"Align",id==1?1:0);}
            Point left=DockEdgePoint(primary.WorkingArea,1,"right",RainmeterDpiContext()),right=DockEdgePoint(neighbor.WorkingArea,2,"left",RainmeterDpiContext());
            DockWrite("Dock1X",left.X);DockWrite("Dock1Y",left.Y);DockWrite("DeckX",left.X);DockWrite("DeckY",left.Y);DockWrite("Dock2X",right.X);DockWrite("Dock2Y",right.Y);
            string[] order={"Clock","Weather","NowPlaying","ScreenModes","Discord","Services","Audio","Actions","System","TextFiles","Whisper"};for(int i=0;i<order.Length;i++){DockWrite(order[i]+"Dock",i<3?1:2);DockWrite(order[i]+"Docked",1);DockWrite(order[i]+"Order",i);DockWrite(order[i]+"NeedsPlacement",0);}
            foreach(var item in new Dictionary<string,int>{{"Audio",236},{"Services",208},{"Clock",128},{"Weather",436},{"Discord",124},{"Actions",148},{"ScreenModes",198}})DockWrite(item.Key+"Height",item.Value);
            DockWrite("DocksVersion",1);
            var map=ReadUiMap();map["Deck"]=FitForMonitor(primary.Bounds,CurrentAutoFit())*CanvasDpi(RainmeterDpiContext(),primary.Bounds);map["Dock2"]=FitForMonitor(neighbor.Bounds,CurrentAutoFit())*CanvasDpi(RainmeterDpiContext(),neighbor.Bounds);SaveUiMap(map);
        }
    }
    static void CreateDock(string from){
        if(!IsDock(from))throw new ArgumentException("Choose a dock.");var state=DockLayout();int id=Enumerable.Range(2,3).FirstOrDefault(n=>LayoutValue(state,"Dock"+n+"Enabled",0)==0);if(id==0)throw new InvalidOperationException("Four docks are already open.");
        using(var dpi=new WindowDpiScope()){
            var windows=GestureWindows();var host=windows[from];Rectangle area=MonitorRectangle(host.Bounds,true);Rectangle logicalHost;using(var owner=new WindowDpiScope(GetWindowDpiAwarenessContext(host.Handle)))logicalHost=WindowRectangle(host.Handle);
            int width=(int)Math.Round(348*CurrentUiSize()/100.0*FitForMonitor(area,CurrentAutoFit())*CanvasDpi(GetWindowDpiAwarenessContext(host.Handle),area)*host.Bounds.Width/(double)logicalHost.Width);int x=host.Bounds.Left-width-12;if(x<area.Left)x=Math.Min(area.Right-width,host.Bounds.Right+12);
            var physical=new WindowBounds{left=x,top=area.Top,right=x+width,bottom=area.Bottom};var info=new GestureMonitorInfo{Size=40};IntPtr monitor=MonitorFromRect(ref physical,2);using(var owner=new WindowDpiScope(GetWindowDpiAwarenessContext(host.Handle)))GetMonitorInfo(monitor,ref info);
            int logicalX=info.Work.left+(int)Math.Round((x-area.Left)*(double)(info.Work.right-info.Work.left)/area.Width);
            DockWrite("Dock"+id+"X",logicalX);DockWrite("Dock"+id+"Y",info.Work.top);DockWrite("Dock"+id+"Width",348);DockWrite("Dock"+id+"Height",64);DockWrite("Dock"+id+"FullHeight",1);DockWrite("Dock"+id+"Align",0);DockWrite("Dock"+id+"Enabled",1);
            var map=ReadUiMap();map[DockName(id)]=FitForMonitor(area,CurrentAutoFit())*CanvasDpi(GetWindowDpiAwarenessContext(host.Handle),area);SaveUiMap(map);
            DeckBang("!ActivateConfig "+Quote(GestureConfig(DockName(id)))+" "+Quote(DockName(id)+".ini"));
        }
    }
    static void CloseDock(string name){if(!IsDock(name)||name=="Deck")throw new ArgumentException("The primary dock remains available.");int id=DockId(name);var state=DockLayout();foreach(string widget in GestureNames.Where(n=>!IsDock(n)))if(LayoutValue(state,widget+"Dock",1)==id)DockWrite(widget+"Dock",1);DockWrite("Dock"+id+"Enabled",0);DeckBang("!DeactivateConfig "+Quote(GestureConfig(name)));ReflowDocks();}
    static void MoveWidgetOrder(string name,int direction){var state=DockLayout();int id=LayoutValue(state,name+"Dock",1);var ordered=GestureNames.Where(n=>!IsDock(n)&&LayoutValue(state,n+"Docked",0)==1&&LayoutValue(state,n+"Dock",1)==id).OrderBy(n=>LayoutValue(state,n+"Order",Array.IndexOf(GestureNames,n))).ToArray();int i=Array.IndexOf(ordered,name),other=i+direction;if(i<0||other<0||other>=ordered.Length)return;string temp=ordered[i];ordered[i]=ordered[other];ordered[other]=temp;for(int j=0;j<ordered.Length;j++)DockWrite(ordered[j]+"Order",j);ReflowDocks();}
}}
