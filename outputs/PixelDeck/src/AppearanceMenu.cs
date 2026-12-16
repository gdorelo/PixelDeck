using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PixelDeck {
internal sealed class DeckMenuItem : ToolStripMenuItem {
    internal DeckMenuItem(string label):base(label){Padding=new Padding(4,0,8,0);}
    public override Size GetPreferredSize(Size constraintSize){
        Size size=base.GetPreferredSize(constraintSize);
        return new Size(size.Width,Math.Max(20,(int)Math.Ceiling(Font.SizeInPoints*1.4+10)));
    }
}
internal sealed class DeckPalette {
    public string name {get;set;} public string panel {get;set;} public string border {get;set;}
    public string text {get;set;} public string muted {get;set;} public string accent {get;set;} public string active {get;set;}
    internal static Color ColorOf(string value) {string[] rgb=value.Split(',');return Color.FromArgb(int.Parse(rgb[0]),int.Parse(rgb[1]),int.Parse(rgb[2]));}
}
internal sealed class DeckMenuColors : ProfessionalColorTable {
    readonly DeckPalette theme;
    internal DeckMenuColors(DeckPalette theme){this.theme=theme;UseSystemColors=false;}
    public override Color ToolStripDropDownBackground {get{return DeckPalette.ColorOf(theme.panel);}}
    public override Color MenuBorder {get{return DeckPalette.ColorOf(theme.border);}}
    public override Color MenuItemSelected {get{return DeckPalette.ColorOf(theme.active);}}
    public override Color MenuItemBorder {get{return DeckPalette.ColorOf(theme.accent);}}
    public override Color ImageMarginGradientBegin {get{return ToolStripDropDownBackground;}}
    public override Color ImageMarginGradientMiddle {get{return ToolStripDropDownBackground;}}
    public override Color ImageMarginGradientEnd {get{return ToolStripDropDownBackground;}}
    public override Color SeparatorDark {get{return MenuBorder;}}
    public override Color SeparatorLight {get{return ToolStripDropDownBackground;}}
}
internal sealed class DeckMenuRenderer : ToolStripProfessionalRenderer {
    readonly DeckPalette theme;
    sealed class Fade {internal double Value,From;internal bool Target;internal long Started;}
    readonly Dictionary<ToolStripItem,Fade> fades=new Dictionary<ToolStripItem,Fade>();
    readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=16};
    internal DeckMenuRenderer(DeckPalette theme):base(new DeckMenuColors(theme)){
        this.theme=theme;RoundedEdges=false;timer.Tick+=(s,e)=>{
            bool running=false;foreach(var pair in fades){if(pair.Key.IsDisposed)continue;Advance(pair.Value);if(pair.Value.Started!=0)running=true;if(pair.Key.Owner!=null)pair.Key.Owner.Invalidate(pair.Key.Bounds);}
            if(!running)timer.Stop();
        };
    }
    static void Advance(Fade fade){if(fade.Started==0)return;double seconds=(Stopwatch.GetTimestamp()-fade.Started)/(double)Stopwatch.Frequency;double progress=Math.Min(1,seconds/(fade.Target?.140:.110));fade.Value=fade.From+((fade.Target?1:0)-fade.From)*(1-Math.Pow(1-progress,3));if(progress>=1)fade.Started=0;}
    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){
        Fade fade;if(!fades.TryGetValue(e.Item,out fade)){fade=new Fade();fades[e.Item]=fade;}
        bool target=e.Item.Selected && e.Item.Enabled;if(target!=fade.Target){Advance(fade);fade.From=fade.Value;fade.Target=target;fade.Started=Stopwatch.GetTimestamp();timer.Start();}
        if(fade.Value>0){var bounds=new Rectangle(1,1,Math.Max(0,e.Item.Width-2),Math.Max(0,e.Item.Height-2));using(var brush=new SolidBrush(Color.FromArgb((int)(255*fade.Value),DeckPalette.ColorOf(theme.active))))e.Graphics.FillRectangle(brush,bounds);using(var pen=new Pen(Color.FromArgb((int)(190*fade.Value),DeckPalette.ColorOf(theme.accent))))e.Graphics.DrawRectangle(pen,bounds);}
    }
    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e) {
        using(var brush=new SolidBrush(DeckPalette.ColorOf(theme.accent))) {
            int x=e.ImageRectangle.Left+3,y=e.ImageRectangle.Top+e.ImageRectangle.Height/2;
            e.Graphics.FillRectangle(brush,x,y,3,3);e.Graphics.FillRectangle(brush,x+3,y+3,3,3);e.Graphics.FillRectangle(brush,x+6,y-3,3,9);
        }
    }
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) {
        // Center the visible glyphs instead of this pixel font's padded line box.
        using(var format=(StringFormat)StringFormat.GenericTypographic.Clone())
        using(var path=new System.Drawing.Drawing2D.GraphicsPath()) {
            format.FormatFlags|=StringFormatFlags.NoWrap;
            path.AddString(e.Text,e.TextFont.FontFamily,(int)e.TextFont.Style,e.TextFont.SizeInPoints*e.Graphics.DpiY/72f,PointF.Empty,format);
            RectangleF ink=path.GetBounds();var state=e.Graphics.Save();
            e.Graphics.SetClip(new Rectangle(Point.Empty,e.Item.Size));
            e.Graphics.TextRenderingHint=System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
            float x=e.TextRectangle.Left-ink.Left,y=(e.Item.Height-ink.Height)/2f-ink.Top;
            using(var brush=new SolidBrush(DeckPalette.ColorOf(e.Item.Enabled?theme.text:theme.muted)))e.Graphics.DrawString(e.Text,e.TextFont,brush,(float)Math.Round(x),(float)Math.Round(y),format);
            e.Graphics.Restore(state);
        }
    }
}
internal static partial class Program {
    [DllImport("gdi32.dll",CharSet=CharSet.Unicode)] static extern int AddFontResourceEx(string path,uint flags,IntPtr reserved);
    [DllImport("gdi32.dll",CharSet=CharSet.Unicode)] static extern bool RemoveFontResourceEx(string path,uint flags,IntPtr reserved);
    static string SaverApp {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PixelDeckSaver","PixelDeckSaver.exe");}}
    static string CurrentTheme() {
        string file=Path.Combine(Path.GetDirectoryName(SaverApp),"Settings.json");
        if(!File.Exists(file))return "space-moss";
        var values=Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(file));object theme;return values.TryGetValue("Theme",out theme)?Convert.ToString(theme):"space-moss";
    }
    static DeckPalette CurrentPalette() {
        var palettes=Json.Deserialize<Dictionary<string,DeckPalette>>(File.ReadAllText(Path.Combine(Root,"Palettes.json")));
        string id=CurrentTheme();return palettes.ContainsKey(id)?palettes[id]:palettes["space-moss"];
    }
    static Font PixelMenuFont() {
        AddFontResourceEx(Path.Combine(Root,"Fonts","5x5_rounded.ttf"),16,IntPtr.Zero);double fit=1;
        using(var dpi=new WindowDpiScope()){PointerPoint point;if(GetPhysicalCursorPos(out point))fit=FitForMonitor(MonitorRectangle(new Rectangle(point.x,point.y,1,1),false),CurrentAutoFit());}
        return new Font("5x5 Rounded",(float)(6.5*CurrentUiSize()/75.0*fit),FontStyle.Regular);
    }
    static void StyleMenu(ContextMenuStrip menu,DeckPalette palette) {
        menu.Renderer=new DeckMenuRenderer(palette);menu.ForeColor=DeckPalette.ColorOf(palette.text);menu.BackColor=DeckPalette.ColorOf(palette.panel);
        menu.ShowImageMargin=false;menu.ShowCheckMargin=true;menu.DropShadowEnabled=false;menu.Padding=new Padding(2);menu.Opacity=.97;
    }
    static void StyleSubmenu(ToolStripMenuItem item,ContextMenuStrip menu){
        item.DropDown.Renderer=menu.Renderer;item.DropDown.BackColor=menu.BackColor;item.DropDown.ForeColor=menu.ForeColor;item.DropDown.Padding=new Padding(2);
        var dropdown=item.DropDown as ToolStripDropDownMenu;if(dropdown!=null){dropdown.ShowImageMargin=false;dropdown.ShowCheckMargin=true;}
    }
    static void StyleDialog(Control control,DeckPalette palette) {
        control.BackColor=DeckPalette.ColorOf(palette.panel);control.ForeColor=DeckPalette.ColorOf(palette.text);
        var combo=control as ComboBox;if(combo!=null){combo.FlatStyle=FlatStyle.Flat;combo.DrawMode=DrawMode.OwnerDrawFixed;combo.ItemHeight=Math.Max(20,combo.Font.Height+4);combo.DrawItem+=(s,e)=>{if(e.Bounds.Width<1)return;using(var fill=new SolidBrush(DeckPalette.ColorOf((e.State&DrawItemState.Selected)!=0?palette.active:palette.panel)))e.Graphics.FillRectangle(fill,e.Bounds);string value=e.Index>=0?combo.GetItemText(combo.Items[e.Index]):combo.Text;TextRenderer.DrawText(e.Graphics,value,combo.Font,new Rectangle(e.Bounds.X+6,e.Bounds.Y,Math.Max(1,e.Bounds.Width-10),e.Bounds.Height),DeckPalette.ColorOf(palette.text),TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);};}
        var button=control as Button;if(button!=null){button.UseVisualStyleBackColor=false;button.FlatStyle=FlatStyle.Flat;button.FlatAppearance.BorderColor=DeckPalette.ColorOf(palette.border);PixelDeckUi.UiFades.Attach(button,control.BackColor,DeckPalette.ColorOf(palette.active),DeckPalette.ColorOf(palette.border),DeckPalette.ColorOf(palette.accent));}
        var list=control as ListView;if(list!=null)foreach(ListViewItem item in list.Items){item.BackColor=control.BackColor;item.ForeColor=control.ForeColor;}
        foreach(Control child in control.Controls)StyleDialog(child,palette);
    }
    static void DeckBang(string command) {
        foreach(var process in Process.GetProcessesByName("Rainmeter"))using(process){
            Process.Start(new ProcessStartInfo(process.MainModule.FileName,command){UseShellExecute=false,CreateNoWindow=true});return;
        }
        throw new InvalidOperationException("Rainmeter is not running.");
    }
    static void DeckCall(string expression,string owner="Deck"){DeckBang("!CommandMeasure Dashboard "+Quote(expression)+" "+Quote(GestureConfig(owner)));}
    static void AppearanceMenu(string[] args) {
        if(args.Length<8 || args.Length>10)throw new ArgumentException("Invalid dropdown anchor.");
        string kind=args[1],owner=args.Length>=9?args[8]:"Deck",widget=args.Length==10?args[9]:null;
        if(kind!="theme" && kind!="background" && kind!="alignment" && kind!="settings" && kind!="widget" && kind!="coverage")throw new ArgumentException("Choose a dropdown.");
        string[] anchorArgs={"scripts","1",args[2],args[3],"32","32",args[6],args[7]};
        // Explicit tile width/height are passed too, so the same method supports future header sizes.
        anchorArgs[4]=args[4];anchorArgs[5]=args[5];
        var palettes=Json.Deserialize<Dictionary<string,DeckPalette>>(File.ReadAllText(Path.Combine(Root,"Palettes.json")));
        string selected=CurrentTheme();if(!palettes.ContainsKey(selected))selected="space-moss";
        DeckPalette palette=palettes[selected];string chosen=null;
        string fontPath=Path.Combine(Root,"Fonts","5x5_rounded.ttf");AddFontResourceEx(fontPath,16,IntPtr.Zero);
        try {using(var dpi=new WindowDpiScope())using(var font=PixelMenuFont()) {
            Rectangle anchor=WindowMenuAnchor(owner,args);
            using(var host=new Form {Text="PixelDeck Dropdown",ShowInTaskbar=false,FormBorderStyle=FormBorderStyle.None,Opacity=0,Size=new Size(1,1),StartPosition=FormStartPosition.Manual,Location=anchor.Location})
            using(var menu=new ContextMenuStrip {Font=font,BackColor=DeckPalette.ColorOf(palette.panel)}) {
                StyleMenu(menu,palette);
                Action<string,string,bool> add=(label,command,check)=>{var item=new DeckMenuItem(label){Checked=check,ForeColor=DeckPalette.ColorOf(palette.text)};item.Click+=(s,e)=>chosen=command;menu.Items.Add(item);};
                Action<ToolStripItemCollection,string,string,bool> child=(items,label,command,check)=>{var item=new DeckMenuItem(label){Checked=check,ForeColor=DeckPalette.ColorOf(palette.text)};item.Click+=(s,e)=>chosen=command;items.Add(item);};
                Func<string,ToolStripMenuItem> submenu=label=>{var item=new DeckMenuItem(label);StyleSubmenu(item,menu);menu.Items.Add(item);return item;};
                var layout=DockLayout();int dock=IsDock(owner)?DockId(owner):LayoutValue(layout,(widget??owner)+"Dock",1);
                Action separators=()=>{int value=LayoutValue(layout,"Separators",1);var item=submenu("SEPARATORS");child(item.DropDownItems,"OFF","call SetSeparators(0)",value==0);child(item.DropDownItems,"ALWAYS VISIBLE","call SetSeparators(1)",value==1);child(item.DropDownItems,"ON HOVER","call SetSeparators(2)",value==2);};
                if(kind=="coverage") {
                    var saved=Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(Path.Combine(Path.GetDirectoryName(SaverApp),"Settings.json")));object value;string coverage=saved.TryGetValue("Coverage",out value)?Convert.ToString(value):"all";
                    add("ALL SCREENS","coverage all",coverage!="main-off");add("MAIN + OTHERS OFF","coverage main-off",coverage=="main-off");
                }
                else if(kind=="theme") {foreach(var entry in palettes)add(entry.Value.name.ToUpperInvariant(),"theme "+entry.Key,selected==entry.Key);}
                else if(kind=="alignment") {
                    int size=CurrentUiSize();add("SIZE 75%","ui-size 75",size==75);add("SIZE 100%","ui-size 100",size==100);add("SIZE 125%","ui-size 125",size==125);
                    add("AUTO FIT ON 1080P","ui-fit "+(CurrentAutoFit()?"off":"on"),CurrentAutoFit());menu.Items.Add(new ToolStripSeparator());
                    bool crisp=GetAwarenessFromDpiAwarenessContext(RainmeterDpiContext())==2;add("CRISP PIXEL RENDERING","crisp "+(crisp?"disable":"enable"),crisp);if(crisp&&!File.Exists(CrispStateFile))menu.Items[menu.Items.Count-1].Enabled=false;menu.Items.Add(new ToolStripSeparator());
                    var saved=Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(Path.Combine(Path.GetDirectoryName(SaverApp),"Settings.json")));
                    object value;string alignment=saved.TryGetValue("Alignment",out value)?Convert.ToString(value):"left";
                    add("LEFT","alignment left",alignment=="left");add("CENTER","alignment center",alignment=="center");add("RIGHT","alignment right",alignment=="right");
                } else if(kind=="background") {
                    string layoutText=File.ReadAllText(Path.Combine(Root,"Layout.inc"));bool clear=System.Text.RegularExpressions.Regex.IsMatch(layoutText,@"(?m)^NoBackground=1\s*$");
                    add("PANEL BACKGROUNDS","background 0",!clear);add("TRANSPARENT","background 1",clear);
                    int opacity=LayoutValue(layout,"BackgroundOpacity",86);var solidity=submenu("SOLIDITY / "+opacity+"%");foreach(int amount in new[]{0,10,25,50,75,86,90,100})child(solidity.DropDownItems,amount+"%","opacity "+amount,opacity==amount);child(solidity.DropDownItems,"CUSTOM...","opacity custom",false);
                    menu.Items.Add(new ToolStripSeparator());separators();
                } else if(kind=="widget") {
                    if(widget==null||!GestureNames.Contains(widget)||IsDock(widget))throw new ArgumentException("Choose a widget.");
                    if(widget=="Clock") {var clocks=PixelDeckShared.WorldClocks.Load();add("WORLD CLOCKS","clock visible",clocks.Visible);add("12 HOUR TIME","clock format",clocks.TwelveHour);var zones=submenu("CITIES / ORDER");foreach(var zone in PixelDeckShared.WorldClocks.Available){var city=new DeckMenuItem(zone.City.ToUpperInvariant()){Checked=clocks.Zones.Contains(zone.Id)};StyleSubmenu(city,menu);child(city.DropDownItems,"SHOW","clock toggle "+zone.Id,clocks.Zones.Contains(zone.Id));child(city.DropDownItems,"MOVE EARLIER","clock up "+zone.Id,false);child(city.DropDownItems,"MOVE LATER","clock down "+zone.Id,false);zones.DropDownItems.Add(city);}add("RESET CITY ORDER","clock reset",false);menu.Items.Add(new ToolStripSeparator());}
                    if(widget=="System") {bool history=LayoutValue(layout,"SystemHistory",1)==1;add("HISTORY TRACES","system SystemHistory "+(history?0:1),history);bool bits=LayoutValue(layout,"SystemBits",0)==1;add("NETWORK IN MB/S","system SystemBits 0",!bits);add("NETWORK IN Mb/S","system SystemBits 1",bits);var adapters=submenu("NETWORK ADAPTER");int selectedAdapter=LayoutValue(layout,"SystemInterface",0);child(adapters.DropDownItems,"AUTOMATIC ACTIVE","system SystemInterface 0",selectedAdapter==0);foreach(var nic in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()){try{var properties=nic.GetIPProperties().GetIPv4Properties();if(properties==null||nic.NetworkInterfaceType==System.Net.NetworkInformation.NetworkInterfaceType.Loopback)continue;child(adapters.DropDownItems,nic.Name.ToUpperInvariant(),"system SystemInterface "+properties.Index,selectedAdapter==properties.Index);}catch(System.Net.NetworkInformation.NetworkInformationException){}}menu.Items.Add(new ToolStripSeparator());}
                    if(widget=="NowPlaying") {var views=submenu("EXPANDED VIEW");int view=LayoutValue(layout,"NowPlayingVisual",0);string[] labels={"ALBUM ART","PIXEL SPECTRUM","MIRRORED SPECTRUM","STEREO VU"};for(int i=0;i<labels.Length;i++)child(views.DropDownItems,labels[i],"player "+i,view==i);menu.Items.Add(new ToolStripSeparator());}
                    if(widget=="Clock")add("ADD / EDIT TIME ZONES...","setup clocks",false);
                    if(widget=="System")add("STORAGE DRIVES...","setup drives",false);
                    if(widget=="Actions")add("EDIT SCRIPT LIST...","setup scripts",false);
                    add("FLOAT WIDGET","assign "+widget+" 0",LayoutValue(layout,widget+"Docked",0)==0);
                    for(int target=1;target<=4;target++)if(LayoutValue(layout,"Dock"+target+"Enabled",target==1?1:0)==1)add("MOVE TO DOCK "+target,"assign "+widget+" "+target,LayoutValue(layout,widget+"Docked",0)==1&&dock==target);
                    menu.Items.Add(new ToolStripSeparator());add("MOVE UP","order "+widget+" -1",false);add("MOVE DOWN","order "+widget+" 1",false);
                } else {
                    add("PERSONAL SETUP...","setup",false);menu.Items.Add(new ToolStripSeparator());
                    separators();var widgets=submenu("ADD / MOVE WIDGETS");
                    foreach(string entry in GestureNames){if(IsDock(entry))continue;string label=entry=="Actions"?"MONITORS + SCRIPTS":entry=="NowPlaying"?"NOW PLAYING":entry=="ScreenModes"?"SCREEN MODES":entry.ToUpperInvariant();var item=new DeckMenuItem(label){Checked=LayoutValue(layout,entry+"Docked",0)==1&&LayoutValue(layout,entry+"Dock",1)==dock};StyleSubmenu(item,menu);
                        child(item.DropDownItems,"FLOAT","assign "+entry+" 0",LayoutValue(layout,entry+"Docked",0)==0);for(int target=1;target<=4;target++)if(LayoutValue(layout,"Dock"+target+"Enabled",target==1?1:0)==1)child(item.DropDownItems,"DOCK "+target,"assign "+entry+" "+target,LayoutValue(layout,entry+"Docked",0)==1&&LayoutValue(layout,entry+"Dock",1)==target);widgets.DropDownItems.Add(item);
                    }
                    menu.Items.Add(new ToolStripSeparator());int align=LayoutValue(layout,"Dock"+dock+"Align",0);
                    var vertical=submenu("VERTICAL ALIGNMENT");child(vertical.DropDownItems,"TOP","call SetVertical(0)",align==0);child(vertical.DropDownItems,"CENTER","call SetVertical(1)",align==1);child(vertical.DropDownItems,"BOTTOM","call SetVertical(2)",align==2);
                    bool hoverHeader=LayoutValue(layout,"Dock"+dock+"HeaderHover",1)==1;var header=submenu("HEADER VISIBILITY");child(header.DropDownItems,"ON HOVER","call SetHeaderHover(1)",hoverHeader);child(header.DropDownItems,"ALWAYS VISIBLE","call SetHeaderHover(0)",!hoverHeader);
                    bool full=LayoutValue(layout,"Dock"+dock+"FullHeight",0)==1;add("FILL MONITOR HEIGHT","call SetFullHeight(1)",full);add("FIT CONTENT HEIGHT","call SetFullHeight(0)",!full);
                    var columns=submenu("COLUMNS");foreach(int count in new[]{1,2,3,4})child(columns.DropDownItems,count+ (count==1?" COLUMN":" COLUMNS"),"call SetSize("+(348+(count-1)*336)+",64,true)",false);
                    var placement=submenu("MONITOR EDGE");var screens=Screen.AllScreens.OrderBy(s=>s.Bounds.X).ToArray();for(int i=0;i<screens.Length;i++){string label=(screens[i].Primary?"MAIN":"DISPLAY "+(i+1))+" "+screens[i].Bounds.Width+" X "+screens[i].Bounds.Height;child(placement.DropDownItems,label+" / LEFT","place "+i+" left",false);child(placement.DropDownItems,label+" / RIGHT","place "+i+" right",false);}
                    menu.Items.Add(new ToolStripSeparator());add("NEW DOCK","new-dock",false);menu.Items[menu.Items.Count-1].Enabled=Enumerable.Range(2,3).Any(n=>LayoutValue(layout,"Dock"+n+"Enabled",0)==0);if(owner!="Deck")add("CLOSE THIS DOCK","close-dock",false);add("TWO DOCKS AT MONITOR SEAM","seam-layout",false);
                    var more=submenu("MORE");child(more.DropDownItems,"DOCK ALL HERE","call DockAll()",false);child(more.DropDownItems,"FLOAT THIS DOCK'S WIDGETS","call FloatAll()",false);child(more.DropDownItems,"CLEAR SELECTION","selection-clear",false);child(more.DropDownItems,"EDIT DEVICES / SERVICES / SCRIPTS","edit",false);child(more.DropDownItems,"REFRESH SUITE","call RefreshSuite()",false);
                }
                menu.Closed+=(s,e)=>host.BeginInvoke((Action)(()=>host.Close()));
                host.Shown+=(s,e)=>menu.Show(new Point(anchor.Left,anchor.Bottom));
                menu.Opened+=(s,e)=>menu.Location=MenuPosition(anchor,menu.Size,Screen.FromRectangle(anchor).WorkingArea);
                Application.Run(host);
            }
        }}finally{RemoveFontResourceEx(fontPath,16,IntPtr.Zero);}
        if(chosen==null){Say("OK","Dropdown closed");return;}
        if(chosen=="setup"){SetupDialog();Say("OK","Setup closed");return;}
        if(chosen.StartsWith("setup ")){if(chosen=="setup clocks")ManageClocks();else if(chosen=="setup drives")ManageDrives();else if(chosen=="setup scripts")ManageScripts();DeckCall("RefreshSuite()");return;}
        if(chosen.StartsWith("theme ") || chosen.StartsWith("alignment ") || chosen.StartsWith("coverage ")){
            using(var process=Process.Start(new ProcessStartInfo(SaverApp,chosen){UseShellExecute=false,CreateNoWindow=true})){process.WaitForExit();if(process.ExitCode!=0)throw new InvalidOperationException("Theme could not be saved.");}
            DeckCall("ThemeChanged()");
        }else if(chosen.StartsWith("ui-size "))UiSizeChange(int.Parse(chosen.Substring(8)));
        else if(chosen.StartsWith("clock ")){var parts=chosen.Split(' ');PixelDeckShared.WorldClocks.Change(parts[1],parts.Length>2?parts[2]:null);DeckCall("RefreshSuite()");}
        else if(chosen.StartsWith("system ")){var parts=chosen.Split(' ');DockWrite(parts[1],int.Parse(parts[2]));DeckCall("RefreshSuite()");}
        else if(chosen.StartsWith("player ")){DockWrite("NowPlayingVisual",int.Parse(chosen.Substring(7)));DockWrite("NowPlayingMode",1);DeckCall("RefreshSuite()");}
        else if(chosen.StartsWith("ui-fit "))UiSizeChange(CurrentUiSize(),chosen.Substring(7)=="on");
        else if(chosen.StartsWith("crisp "))SwitchCrisp(chosen.Substring(6)=="enable");
        else if(chosen.StartsWith("background "))DeckCall("SetBackground("+chosen.Substring(11)+")");
        else if(chosen.StartsWith("opacity ")){int amount=chosen.Substring(8)=="custom"?ChooseOpacity():int.Parse(chosen.Substring(8));if(amount>=0)DeckCall("SetOpacity("+amount+")");}
        else if(chosen.StartsWith("call "))DeckCall(chosen.Substring(5),owner);
        else if(chosen.StartsWith("assign ")){string[] parts=chosen.Split(' ');AssignWidget(parts[1],int.Parse(parts[2]));}
        else if(chosen.StartsWith("order ")){string[] parts=chosen.Split(' ');MoveWidgetOrder(parts[1],int.Parse(parts[2]));}
        else if(chosen.StartsWith("place ")){string[] parts=chosen.Split(' ');PlaceDock(owner,int.Parse(parts[1]),parts[2]);}
        else if(chosen=="new-dock")CreateDock(owner);
        else if(chosen=="close-dock")CloseDock(owner);
        else if(chosen=="seam-layout"){SetupDocks(true);DeckCall("RefreshSuite()");}
        else if(chosen=="screen-modes")DeckCall("ShowScreenModes()");
        else if(chosen=="selection-clear")SelectionCommand("clear");
        else if(chosen=="edit")Process.Start(new ProcessStartInfo("notepad.exe",Quote(ConfigFile)){UseShellExecute=true});
        Say("OK","Appearance updated");
    }
}
}
