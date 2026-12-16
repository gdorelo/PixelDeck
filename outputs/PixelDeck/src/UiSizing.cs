using System;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;using System.Globalization;using System.IO;using System.Linq;using System.Threading;
namespace PixelDeck {
internal static partial class Program {
    static int CurrentUiSize(){string file=Path.Combine(Path.GetDirectoryName(SaverApp),"Settings.json");if(!File.Exists(file))return 100;var s=Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(file));object value;return s.TryGetValue("UiSize",out value)?Convert.ToInt32(value):75;}
    static bool CurrentAutoFit(){string file=Path.Combine(Path.GetDirectoryName(SaverApp),"Settings.json");if(!File.Exists(file))return true;var s=Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(file));object value;return !s.TryGetValue("AutoFit1080",out value)||Convert.ToBoolean(value);}
    static string UiMapFile {get{return Path.Combine(StateDir,"UiScaleMap.inc");}}
    static Dictionary<string,double> ReadUiMap(){var result=new Dictionary<string,double>();if(File.Exists(UiMapFile))foreach(string line in File.ReadAllLines(UiMapFile)){string[] p=line.Split('=');double n;if(p.Length==2 && double.TryParse(p[1],NumberStyles.Float,CultureInfo.InvariantCulture,out n))result[p[0]]=n;}return result;}
    static void SaveUiMap(Dictionary<string,double> map){Directory.CreateDirectory(StateDir);string text=string.Join("\n",GestureNames.Where(map.ContainsKey).Select(n=>n+"="+map[n].ToString("0.######",CultureInfo.InvariantCulture)))+"\n";if(File.Exists(UiMapFile)&&File.ReadAllText(UiMapFile)==text)return;string temporary=UiMapFile+"."+Guid.NewGuid().ToString("N")+".tmp";File.WriteAllText(temporary,text);if(File.Exists(UiMapFile))File.Replace(temporary,UiMapFile,null);else File.Move(temporary,UiMapFile);}
    static Rectangle MonitorRectangle(Rectangle rect,bool work){var bounds=new WindowBounds{left=rect.Left,top=rect.Top,right=rect.Right,bottom=rect.Bottom};var info=new GestureMonitorInfo{Size=40};if(!GetMonitorInfo(MonitorFromRect(ref bounds,2),ref info))throw new InvalidOperationException("Monitor information is unavailable.");WindowBounds r=work?info.Work:info.Screen;return Rectangle.FromLTRB(r.left,r.top,r.right,r.bottom);}
    static double FitForMonitor(Rectangle monitor,bool enabled){return enabled?Math.Max(.75,Math.Min(1,Math.Min(monitor.Width,monitor.Height)/1440.0)):1;}
    static void UpdateUiMap(bool rearrange){
        using(var activeGesture=new Mutex(false,"Local\\PixelDeck-Gesture")){
            bool free=false;try{try{free=activeGesture.WaitOne(0);}catch(AbandonedMutexException){free=true;}if(!free)return;
                using(var guard=new Mutex(false,"Local\\PixelDeck-UiSizing")){bool acquired=false;try{try{acquired=guard.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}if(!acquired)return;
                    using(var dpi=new WindowDpiScope()){
                        var windows=GestureWindows();var map=ReadUiMap();var changed=new HashSet<string>();bool enabled=CurrentAutoFit();
                        foreach(var item in windows){Rectangle monitor=MonitorRectangle(item.Value.Bounds,false);if(!monitor.Contains(item.Value.Bounds))continue;double fit=FitForMonitor(monitor,enabled)*CanvasDpi(GetWindowDpiAwarenessContext(item.Value.Handle),monitor),old;bool had=map.TryGetValue(item.Key,out old);if(!had||Math.Abs(old-fit)>.001){map[item.Key]=fit;changed.Add(item.Key);}}
                        if(changed.Count>0)PreparePixelImages();
                        SaveUiMap(map);if(rearrange && changed.Count>0)ApplyUiWindows(windows,changed);
                    }
                }finally{if(acquired)guard.ReleaseMutex();}}
            }finally{if(free)activeGesture.ReleaseMutex();}
        }
    }
    static void UiSizeChange(int percent,bool? fit=null){
        if(percent!=75 && percent!=100 && percent!=125)throw new ArgumentException("Choose 75, 100 or 125 percent.");
        using(var dpi=new WindowDpiScope()){
            var before=GestureWindows();int oldSize=CurrentUiSize();bool oldFit=CurrentAutoFit();var oldMap=ReadUiMap();
            using(var process=Process.Start(new ProcessStartInfo(SaverApp,fit.HasValue?"ui-fit "+(fit.Value?"on":"off"):"size "+percent){UseShellExecute=false,CreateNoWindow=true})){if(!process.WaitForExit(5000)||process.ExitCode!=0)throw new InvalidOperationException("The display size could not be saved.");}
            try{UpdateUiMap(false);ApplyUiWindows(before,new HashSet<string>(before.Keys));}
            catch(InvalidOperationException){
                using(var restore=Process.Start(new ProcessStartInfo(SaverApp,fit.HasValue?"ui-fit "+(oldFit?"on":"off"):"size "+oldSize){UseShellExecute=false,CreateNoWindow=true})){if(!restore.WaitForExit(5000)||restore.ExitCode!=0)throw new InvalidOperationException("The previous display size could not be restored.");}
                SaveUiMap(oldMap);ScaleWindows(before,new HashSet<string>(before.Keys));var restored=GestureWindows();
                foreach(var item in before.Where(w=>restored.ContainsKey(w.Key))){var window=restored[item.Key];PositionGroup(new[]{window},new Point(item.Value.Bounds.X-window.Bounds.X,item.Value.Bounds.Y-window.Bounds.Y));}
                GestureBatch(before.Keys.Select(name=>GestureCall(name,"EndDrag()")));
                throw new InvalidOperationException("That size does not fit on the current monitors. The previous size and positions were restored. Move or dock a widget and try again.");
            }
        }
        Say("OK","Display size updated");
    }
    static void ScaleWindows(Dictionary<string,GestureWindow> before,HashSet<string> changed){
        foreach(var item in before.Where(p=>changed.Contains(p.Key)))GestureSend(item.Value.Handle,"[!CommandMeasure Scale \"Apply()\" "+Quote(GestureConfig(item.Key))+"]");
        GestureBatch(before.Keys.Where(IsDock).Select(name=>GestureCall(name,"Reflow()")));Thread.Sleep(320);
    }
    static Dictionary<string,Point> PackUiWindows(Dictionary<string,GestureWindow> before,Dictionary<string,GestureWindow> after,HashSet<string> changed){
        var result=new Dictionary<string,Point>();var fixedBounds=after.Where(w=>!changed.Contains(w.Key)).Select(w=>w.Value.Bounds).ToList();
        var items=before.Values.Where(w=>changed.Contains(w.Name)&&after.ContainsKey(w.Name)).OrderByDescending(w=>(long)after[w.Name].Bounds.Width*after[w.Name].Bounds.Height).ToArray();int nodes=0;
        Func<int,bool> place=null;place=index=>{
            if(index==items.Length)return true;if(++nodes>8000)return false;
            var item=items[index];Rectangle area=MonitorRectangle(item.Bounds,true);Size size=after[item.Name].Bounds.Size;
            if(size.Width>area.Width || size.Height>area.Height)return false;
            var xs=new HashSet<int>{area.Left,area.Right-size.Width,Math.Max(area.Left,Math.Min(item.Bounds.Left,area.Right-size.Width))};
            var ys=new HashSet<int>{area.Top,area.Bottom-size.Height,Math.Max(area.Top,Math.Min(item.Bounds.Top,area.Bottom-size.Height))};
            foreach(Rectangle b in fixedBounds.Where(b=>b.IntersectsWith(area))){xs.Add(b.Right+10);xs.Add(b.Left-size.Width-10);ys.Add(b.Bottom+10);ys.Add(b.Top-size.Height-10);}
            var candidates=(from x in xs from y in ys let r=new Rectangle(x,y,size.Width,size.Height) where area.Contains(r)&&!fixedBounds.Any(b=>b.IntersectsWith(r)) orderby Math.Abs((long)x-item.Bounds.X)+Math.Abs((long)y-item.Bounds.Y) select r).Take(60).ToArray();
            foreach(Rectangle candidate in candidates){result[item.Name]=candidate.Location;fixedBounds.Add(candidate);if(place(index+1))return true;fixedBounds.RemoveAt(fixedBounds.Count-1);result.Remove(item.Name);}return false;
        };
        if(!place(0))throw new InvalidOperationException("No free space for the selected size.");return result;
    }
    static void ApplyUiWindows(Dictionary<string,GestureWindow> before,HashSet<string> changed){
        ScaleWindows(before,changed);
        var after=GestureWindows();var occupied=after.Where(p=>!changed.Contains(p.Key)).Select(p=>p.Value.Bounds).ToList();
        var plans=new Dictionary<string,Point>();
        var pending=before.Values.Where(w=>changed.Contains(w.Name)&&after.ContainsKey(w.Name)).OrderByDescending(w=>w.Bounds.Left).ThenBy(w=>w.Bounds.Top).ToList();
        try{while(pending.Count>0){
            GestureWindow anchor=pending[0];Rectangle area=MonitorRectangle(anchor.Bounds,true);var column=pending.Where(w=>Math.Abs(w.Bounds.Left-anchor.Bounds.Left)<24 && MonitorRectangle(w.Bounds,true)==area).OrderBy(w=>w.Bounds.Top).ToArray();
            int width=column.Max(w=>after[w.Name].Bounds.Width),oldWidth=column.Max(w=>w.Bounds.Width);
            int x=Math.Abs(anchor.Bounds.Left+oldWidth-area.Right)<32?area.Right-width:anchor.Bounds.Left;x=Math.Max(area.Left,Math.Min(x,area.Right-width));
            int y=Math.Max(area.Top,column[0].Bounds.Top),oldBottom=column[0].Bounds.Top;
            foreach(var window in column){
                Rectangle actual=after[window.Name].Bounds;int gap=window==column[0]?0:Math.Max(8,Math.Min(48,window.Bounds.Top-oldBottom));y+=gap;
                Rectangle preferred=new Rectangle(x,y,actual.Width,actual.Height);Point point=FreeWidgetPosition(preferred,occupied.ToArray(),new[]{area});
                var placed=new Rectangle(point,actual.Size);plans[window.Name]=point;occupied.Add(placed);if(point.X==x)y=placed.Bottom;oldBottom=window.Bounds.Bottom;pending.Remove(window);
            }
        }}catch(InvalidOperationException){plans=PackUiWindows(before,after,changed);}
        foreach(var plan in plans){var window=after[plan.Key];PositionGroup(new[]{window},new Point(plan.Value.X-window.Bounds.X,plan.Value.Y-window.Bounds.Y));}
        GestureBatch(plans.Keys.Select(name=>GestureCall(name,"EndDrag()")));SelectionCommand("clear");
    }
}
}
