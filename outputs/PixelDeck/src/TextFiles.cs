using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace PixelDeck {
    internal sealed class TextDocument {
        internal const int MaxBytes=2*1024*1024;
        internal string PathName, Text="";
        Encoding encoding=new UTF8Encoding(false,true);
        string lineEnding="\r\n", originalHash;

        internal string DraftPath {
            get{
                string key=Hash(Encoding.UTF8.GetBytes(Path.GetFullPath(PathName).ToUpperInvariant())).Replace('/','_').Replace('+','-');
                return Path.Combine(Program.StateDir,"TextDrafts",key+".draft");
            }
        }
        internal void StoreDraft(string value){
            string path=DraftPath;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var bytes=Encoding.UTF8.GetBytes(originalHash+"\n"+value);
            var protectedBytes=ProtectedData.Protect(bytes,Encoding.UTF8.GetBytes(path),DataProtectionScope.CurrentUser);
            WriteAtomic(path,protectedBytes,File.Exists(path));
        }
        internal string RestoreDraft(out bool conflict){
            string path=DraftPath;conflict=false;
            if(!File.Exists(path))return Text;
            var bytes=ProtectedData.Unprotect(File.ReadAllBytes(path),Encoding.UTF8.GetBytes(path),DataProtectionScope.CurrentUser);
            string packet=Encoding.UTF8.GetString(bytes);
            int split=packet.IndexOf('\n');
            if(split<0)throw new IOException("Invalid draft.");
            conflict=packet.Substring(0,split)!=originalHash;
            if(conflict)originalHash=packet.Substring(0,split);
            return packet.Substring(split+1);
        }
        static string Hash(byte[] bytes) {
            using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(bytes));
        }
        static byte[] ReadBytes(string path) {
            using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
                if(file.Length>MaxBytes)throw new IOException("Pixel Deck opens text files up to 2 MB.");
                using(var copy=new MemoryStream()){
                    var buffer=new byte[8192];int read;
                    while((read=file.Read(buffer,0,buffer.Length))!=0){
                        if(copy.Length+read>MaxBytes)throw new IOException("Pixel Deck opens text files up to 2 MB.");
                        copy.Write(buffer,0,read);
                    }
                    return copy.ToArray();
                }
            }
        }
        static string NormalizeLines(string value) {return value.Replace("\r\n","\n").Replace('\r','\n');}
        internal static TextDocument Read(string path) {
            path=Path.GetFullPath(path);
            byte[] bytes=ReadBytes(path);int bom=0;
            Encoding format=new UTF8Encoding(false,true);
            if(bytes.Length>=3&&bytes[0]==239&&bytes[1]==187&&bytes[2]==191){format=new UTF8Encoding(true,true);bom=3;}
            else if(bytes.Length>=2&&bytes[0]==255&&bytes[1]==254){format=new UnicodeEncoding(false,true,true);bom=2;}
            else if(bytes.Length>=2&&bytes[0]==254&&bytes[1]==255){format=new UnicodeEncoding(true,true,true);bom=2;}
            string text;
            try{text=format.GetString(bytes,bom,bytes.Length-bom);}
            catch(DecoderFallbackException){throw new IOException("This file is not valid UTF-8 or UTF-16 text.");}
            if(text.Any(c=>char.IsControl(c)&&c!='\r'&&c!='\n'&&c!='\t'&&c!='\f'))throw new IOException("This file contains binary data.");
            int firstBreak=text.IndexOfAny(new[]{'\n','\r'});
            string eol=firstBreak<0?"\r\n":text[firstBreak]=='\n'?"\n":firstBreak+1<text.Length&&text[firstBreak+1]=='\n'?"\r\n":"\r";
            return new TextDocument{PathName=path,Text=NormalizeLines(text).Replace("\n","\r\n"),encoding=format,lineEnding=eol,originalHash=Hash(bytes)};
        }
        internal void Save(string path,string text) {
            path=Path.GetFullPath(path);
            bool same=string.Equals(path,PathName,StringComparison.OrdinalIgnoreCase);
            bool exists=File.Exists(path);
            if(same&&(!exists||originalHash!=Hash(ReadBytes(path))))throw new IOException("This file changed outside Pixel Deck. Use Save As to keep your edits.");
            var bytes=encoding.GetPreamble().Concat(encoding.GetBytes(NormalizeLines(text).Replace("\n",lineEnding))).ToArray();
            if(bytes.Length>MaxBytes)throw new IOException("Pixel Deck saves text files up to 2 MB.");
            WriteAtomic(path,bytes,exists);
            PathName=path;Text=text;originalHash=Hash(bytes);
        }
        internal static void WriteAtomic(string path,byte[] bytes,bool replace) {
            string temp=path+".pixeldeck-"+Guid.NewGuid().ToString("N")+".tmp";
            try{
                using(var file=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None))file.Write(bytes,0,bytes.Length);
                if(replace)File.Replace(temp,path,null);else File.Move(temp,path);
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
    }

    internal static partial class Program {
        const int TextTabLimit=8, TextPreviewLines=64;
        const string TextEditorTitle="Pixel Deck | Text Files";
        static string TextStatePath {get{return Path.Combine(StateDir,"TextFiles.json");}}
        sealed class TextWorkspace {
            public string[] Paths=new string[0];
            public int Selected;
        }
        static TextWorkspace ReadTextWorkspace() {
            try {
                if(File.Exists(TextStatePath)){
                    var state=Json.Deserialize<TextWorkspace>(File.ReadAllText(TextStatePath));
                    if(state!=null&&state.Paths!=null){
                        state.Paths=state.Paths.Where(path=>!string.IsNullOrEmpty(path)).Distinct(StringComparer.OrdinalIgnoreCase).Take(TextTabLimit).ToArray();
                        return state;
                    }
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}catch(InvalidOperationException){}
            return new TextWorkspace();
        }
        // Document text is never a Rainmeter command, option expression, or file path argument.
        internal static string TextPreviewLiteral(string value,int limit) {
            value=value.Replace("\t","    ").Replace("[","［").Replace("]","］").Replace("#","＃").Replace("%","％");
            value=new string(value.Where(c=>!char.IsControl(c)&&c!='\u2028'&&c!='\u2029').ToArray());
            if(value.Length<=limit)return value;
            int end=limit-1;
            if(end>0&&char.IsHighSurrogate(value[end-1]))end--;
            return value.Substring(0,end)+"…";
        }
        static void WriteWorkspace(TextWorkspace state) {
            Directory.CreateDirectory(StateDir);
            TextDocument.WriteAtomic(TextStatePath,Encoding.UTF8.GetBytes(Json.Serialize(state)),File.Exists(TextStatePath));
        }
        static void ChangeTabs(TextWorkspace state,int close,string[] additions) {
            var paths=state.Paths.ToList();
            int current=state.Selected;
            if(close>0 && close<=paths.Count){
                paths.RemoveAt(close-1);
                if(current>close)current--;
            }
            foreach(string path in additions){
                int index=paths.FindIndex(p=>string.Equals(p,path,StringComparison.OrdinalIgnoreCase));
                if(index<0){
                    if(paths.Count>=TextTabLimit){MessageBox.Show("Close a tab first. Eight files are already open.",TextEditorTitle);break;}
                    try{TextDocument.Read(path);}
                    catch(Exception ex){if(!(ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException))throw;
                        MessageBox.Show(ex.Message,TextEditorTitle);continue;
                    }
                    paths.Add(path);index=paths.Count-1;
                }
                current=index+1;
            }
            WriteWorkspace(new TextWorkspace{Paths=paths.ToArray(),Selected=Math.Min(paths.Count,Math.Max(1,current))});
        }
        static OpenFileDialog Picker(TextWorkspace state) {
            string file=state.Paths.ElementAtOrDefault(Math.Max(0,state.Selected-1));
            return new OpenFileDialog{Title="Open text files",Multiselect=true,CheckFileExists=true,
                InitialDirectory=file==null?Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments):Path.GetDirectoryName(file),
                Filter="Text files|*.txt;*.md;*.log;*.csv;*.json;*.ini;*.yaml;*.yml|All files|*.*"};
        }
        static void ViewText(int requested,int start,int rows) {
            var workspace=ReadTextWorkspace();
            int chosen=workspace.Paths.Length==0?0:Math.Max(1,Math.Min(requested==0?workspace.Selected:requested,workspace.Paths.Length));
            if(requested>0 && chosen!=workspace.Selected){
                using(var gate=new Mutex(false,"Local\\PixelDeck-TextFiles")){
                    bool acquired;try{acquired=gate.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}
                    if(acquired)try{
                        if(workspace.Paths.SequenceEqual(ReadTextWorkspace().Paths)){workspace.Selected=chosen;WriteWorkspace(workspace);}
                    }finally{gate.ReleaseMutex();}
                }
            }
            if(rows==0){
                Console.WriteLine("tabs|"+chosen);
                foreach(string path in workspace.Paths){
                    string stem=Path.GetFileNameWithoutExtension(path);
                    DateTime instant;
                    string label=DateTime.TryParseExact(stem,"yyyyMMdd-HHmmss-ffffff",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out instant)
                        ? instant.ToString("HH:mm")+" Voice" : Path.GetFileName(path);
                    Console.WriteLine("tab|"+TextPreviewLiteral(label,80));
                }
                return;
            }
            var lines=new string[0];string hint="OPEN A FILE OR START A NOTE";
            if(chosen>0){
                try{
                    lines=TextDocument.Read(workspace.Paths[chosen-1]).Text.Split(new[]{"\r\n"},StringSplitOptions.None);
                    if(lines.Length==1&&lines[0].Length==0)lines=new string[0];
                    hint=lines.Length==0?"EMPTY FILE":"";
                }catch(IOException){hint="FILE COULD NOT BE PREVIEWED";}catch(UnauthorizedAccessException){hint="FILE ACCESS DENIED";}catch(ArgumentException){hint="FILE COULD NOT BE PREVIEWED";}
            }
            int first=Math.Max(0,Math.Min(start,Math.Max(0,lines.Length-rows)));
            Console.WriteLine("text|"+chosen+"|"+first+"|"+lines.Length+"|"+hint);
            foreach(string path in workspace.Paths)Console.WriteLine("tab|"+TextPreviewLiteral(Path.GetFileName(path),80));
            foreach(string line in lines.Skip(first).Take(TextPreviewLines))Console.WriteLine("line|"+TextPreviewLiteral(line,96));
        }
        static void TextFilesCommand(string[] args) {
            if(args.Length==3 && args[1]=="tabs"){ViewText(int.Parse(args[2]),0,0);return;}
            if(args.Length==3 && args[1]=="reader"){ReadInDock(int.Parse(args[2]));return;}
            if((args.Length==4||args.Length==5)&&args[1]=="view"){
                ViewText(int.Parse(args[2]),int.Parse(args[3]),args.Length==5?Math.Min(64,Math.Max(1,int.Parse(args[4]))):9);return;
            }
            if(args.Length!=4||args[1]!="editor"||!new[]{"open","new","edit","close","create"}.Contains(args[2]))throw new ArgumentException("Choose text view or text editor.");
            int selected=int.Parse(args[3]);
            using(var single=new Mutex(false,"Local\\PixelDeck-TextFiles")){
                bool acquired;try{acquired=single.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}
                if(!acquired){
                    IntPtr existing=GestureControlWindow(null,TextEditorTitle);
                    if(existing!=IntPtr.Zero){Native.ShowWindow(existing,9);Native.SetForegroundWindow(existing);}
                    return;
                }
                try{using(var dpi=new WindowDpiScope()){
                    if(args[2]=="close"){ChangeTabs(ReadTextWorkspace(),selected,new string[0]);return;}
                    if(args[2]=="create"){
                        var state=ReadTextWorkspace();
                        if(state.Paths.Length>=TextTabLimit){MessageBox.Show("Close a tab before creating another file.",TextEditorTitle);return;}
                        using(var picker=new SaveFileDialog{Title="Create a new text file",FileName="Note.txt",DefaultExt="txt",Filter="Text file|*.txt|All files|*.*",InitialDirectory=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)}){
                            if(picker.ShowDialog()!=DialogResult.OK)return;
                            if(File.Exists(picker.FileName)){MessageBox.Show("Use Open to edit an existing file.",TextEditorTitle);return;}
                            try{TextDocument.WriteAtomic(picker.FileName,new byte[0],false);}
                            catch(IOException error){MessageBox.Show(error.Message,TextEditorTitle);return;}
                            catch(UnauthorizedAccessException error){MessageBox.Show(error.Message,TextEditorTitle);return;}
                            ChangeTabs(state,0,new[]{picker.FileName});
                        }
                        return;
                    }
                    if(args[2]=="open"){
                        var state=ReadTextWorkspace();
                        using(var picker=Picker(state))if(picker.ShowDialog()==DialogResult.OK)ChangeTabs(state,0,picker.FileNames);
                        return;
                    }
                    using(var editor=new TextEditor(ReadTextWorkspace(),selected,args[2])){
                    editor.Shown+=(s,e)=>editor.BeginInvoke(new Action(()=>{Native.ShowWindow(editor.Handle,5);editor.Activate();}));
                    editor.ShowDialog();
                }}}finally{single.ReleaseMutex();}
            }
        }
        static void NotifyTextViewer() {
            try{
                var layout=DockLayout();bool docked=LayoutValue(layout,"TextFilesDocked",1)==1;
                int fallback=LayoutValue(layout,"Dock2Enabled",0)==1?2:1;
                string owner=docked?DockName(LayoutValue(layout,"TextFilesDock",fallback)):"TextFiles";
                GestureWindow window;
                if(!GestureWindows().TryGetValue(owner,out window))return;
                GestureSend(window.Handle,"[!CommandMeasure "+(docked?"TextFiles_UI":"UI")+" \"Reload()\" "+Quote(GestureConfig(owner))+"]");
            }catch(IOException){}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
        }
        sealed class TextEditor:Form {
            sealed class Tab {
                internal TextDocument Document;
                internal TabPage Page;
                internal TextBox Input;
                internal bool Dirty {get{return Input.Text!=Document.Text;}}
            }
            readonly List<Tab> documents=new List<Tab>();
            readonly TabControl tabs=new TabControl{Dock=DockStyle.Fill,DrawMode=TabDrawMode.OwnerDrawFixed,SizeMode=TabSizeMode.Fixed,ItemSize=new Size(124,30)};
            readonly Label status=new Label{Dock=DockStyle.Bottom,Height=31,TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(10,0,8,0),AutoEllipsis=true};
            readonly DeckPalette palette=CurrentPalette();
            Font textFont=new Font("Consolas",Math.Max(5,Math.Min(18,LayoutValue(DockLayout(),"TextFilesFont",10)+1)));
            bool loading=true;
            Tab Active {get{return tabs.SelectedTab==null?null:(Tab)tabs.SelectedTab.Tag;}}
            internal TextEditor(TextWorkspace workspace,int selected,string action) {
                Text=TextEditorTitle;MinimumSize=new Size(480,350);ClientSize=new Size(710,500);StartPosition=FormStartPosition.CenterScreen;
                AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;Padding=new Padding(10,0,10,0);
                var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=46,Padding=new Padding(0,7,0,4),WrapContents=false,AutoScroll=true};
                AddButton(bar,"New",()=>Add(new TextDocument()));AddButton(bar,"Open…",OpenFiles);
                AddButton(bar,"Save",()=>Save(Active,false));AddButton(bar,"Save as…",()=>Save(Active,true));AddButton(bar,"Close tab",CloseTab);
                AddButton(bar,"A-",()=>Zoom(-1));AddButton(bar,"A+",()=>Zoom(1));
                Controls.Add(tabs);Controls.Add(status);Controls.Add(bar);
                tabs.DrawItem+=DrawTab;tabs.SelectedIndexChanged+=(s,e)=>UpdateStatus();
                foreach(var path in workspace.Paths){try{Add(TextDocument.Read(path));}catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}}
                string chosen=workspace.Paths.ElementAtOrDefault(Math.Max(1,selected==0?workspace.Selected:selected)-1);
                var tab=documents.FirstOrDefault(d=>string.Equals(d.Document.PathName,chosen,StringComparison.OrdinalIgnoreCase));
                if(tab!=null)tabs.SelectedTab=tab.Page;
                else if(tabs.TabCount>0)tabs.SelectedIndex=0;
                StyleDialog(this,palette);loading=false;UpdateStatus();
                Shown+=(s,e)=>BeginInvoke(new Action(()=>{
                    if(action=="new"||documents.Count==0)Add(new TextDocument());
                    if(Active!=null)Active.Input.Focus();
                }));
                FormClosing+=(s,e)=>{foreach(var item in documents.ToArray())if(!Confirm(item)){e.Cancel=true;return;}Persist();};
            }
            void AddButton(FlowLayoutPanel bar,string label,Action action) {
                var button=new Button{Text=label,AutoSize=true,Height=29,Margin=new Padding(0,0,6,0),Padding=new Padding(7,0,7,0)};
                button.Click+=(s,e)=>action();bar.Controls.Add(button);
            }
            void Zoom(int delta){
                Font old=textFont;
                textFont=new Font("Consolas",Math.Max(5,Math.Min(24,old.Size+delta)));
                foreach(var tab in documents)tab.Input.Font=textFont;
                old.Dispose();
            }
            void DrawTab(object sender,DrawItemEventArgs args) {
                var page=tabs.TabPages[args.Index];bool active=args.Index==tabs.SelectedIndex;
                using(var fill=new SolidBrush(DeckPalette.ColorOf(active?palette.active:palette.panel)))args.Graphics.FillRectangle(fill,args.Bounds);
                TextRenderer.DrawText(args.Graphics,page.Text,Font,Rectangle.Inflate(args.Bounds,-8,0),DeckPalette.ColorOf(active?palette.text:palette.muted),TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
            }
            void Add(TextDocument document) {
                if(documents.Count>=TextTabLimit){status.Text="Close a tab before opening another file.";return;}
                var tab=new Tab{Document=document,Page=new TabPage(),Input=new TextBox{Dock=DockStyle.Fill,Multiline=true,AcceptsTab=true,AcceptsReturn=true,WordWrap=false,ScrollBars=ScrollBars.Both,MaxLength=TextDocument.MaxBytes,Font=textFont,BorderStyle=BorderStyle.FixedSingle}};
                tab.Input.Text=document.Text;document.Text=tab.Input.Text;
                tab.Page.Tag=tab;tab.Page.Controls.Add(tab.Input);documents.Add(tab);
                tab.Input.TextChanged+=(s,e)=>{Rename(tab);UpdateStatus();};
                Rename(tab);tabs.TabPages.Add(tab.Page);tabs.SelectedTab=tab.Page;
                if(!loading){StyleDialog(tab.Page,palette);tab.Input.Focus();}
            }
            void OpenFiles() {
                using(var dialog=Picker(ReadTextWorkspace())){
                    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                    foreach(string path in dialog.FileNames){
                        var existing=documents.FirstOrDefault(d=>string.Equals(path,d.Document.PathName,StringComparison.OrdinalIgnoreCase));
                        if(existing!=null){tabs.SelectedTab=existing.Page;continue;}
                        if(documents.Count>=TextTabLimit){status.Text="Close a tab before opening another file.";break;}
                        try{Add(TextDocument.Read(path));}catch(IOException error){ShowError(error);}catch(UnauthorizedAccessException error){ShowError(error);}
                    }
                    Persist();
                }
            }
            bool Save(Tab tab,bool asNew) {
                if(tab==null)return false;
                string path=tab.Document.PathName;
                if(!asNew&&path!=null&&!tab.Dirty)return true;
                if(path==null||asNew){
                    using(var dialog=new SaveFileDialog{Title="Save text file",FileName=path==null?"note.txt":Path.GetFileName(path),AddExtension=true,DefaultExt="txt",OverwritePrompt=true,Filter="Text file|*.txt|All files|*.*"}){
                        if(dialog.ShowDialog(this)!=DialogResult.OK)return false;
                        path=dialog.FileName;
                    }
                }
                if(documents.Any(item=>item!=tab&&string.Equals(item.Document.PathName,path,StringComparison.OrdinalIgnoreCase))){status.Text="That file is already open in another tab.";return false;}
                try{tab.Document.Save(path,tab.Input.Text);}
                catch(IOException error){ShowError(error);return false;}catch(UnauthorizedAccessException error){ShowError(error);return false;}catch(ArgumentException error){ShowError(error);return false;}
                Rename(tab);UpdateStatus();Persist();return true;
            }
            bool Confirm(Tab tab) {
                if(!tab.Dirty)return true;
                tabs.SelectedTab=tab.Page;
                var answer=MessageBox.Show(this,"Save changes to "+FileLabel(tab)+"?",TextEditorTitle,MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);
                return answer==DialogResult.No||(answer==DialogResult.Yes&&Save(tab,false));
            }
            void CloseTab() {
                Tab tab=Active;if(tab==null||!Confirm(tab))return;
                documents.Remove(tab);tabs.TabPages.Remove(tab.Page);tab.Page.Dispose();UpdateStatus();Persist();
            }
            static string FileLabel(Tab tab) {return tab.Document.PathName==null?"Untitled":Path.GetFileName(tab.Document.PathName);}
            void Rename(Tab tab){tab.Page.Text=FileLabel(tab)+(tab.Dirty?" *":"");tabs.Invalidate();}
            void UpdateStatus() {
                Tab tab=Active;
                status.Text=tab==null?"Open a file or start a note.":(tab.Dirty?"Unsaved  |  ":"")+(tab.Document.PathName??"Untitled");
            }
            void ShowError(Exception error){MessageBox.Show(this,error.Message,TextEditorTitle,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
            void Persist() {
                var paths=documents.Where(d=>d.Document.PathName!=null).Select(d=>d.Document.PathName).ToArray();
                int selected=Active==null?0:Array.IndexOf(paths,Active.Document.PathName)+1;
                try{
                    WriteWorkspace(new TextWorkspace{Paths=paths,Selected=selected});
                    NotifyTextViewer();
                }catch(IOException){status.Text="The file is available, but Pixel Deck couldn't remember the tabs.";}catch(UnauthorizedAccessException){status.Text="Pixel Deck couldn't remember the tabs.";}
            }
            protected override bool ProcessCmdKey(ref Message message,Keys key) {
                switch(key){
                    case Keys.Control|Keys.T: Add(new TextDocument());return true;
                    case Keys.Control|Keys.O: OpenFiles();return true;
                    case Keys.Control|Keys.S: Save(Active,false);return true;
                    case Keys.Control|Keys.Shift|Keys.S: Save(Active,true);return true;
                    case Keys.Control|Keys.W: CloseTab();return true;
                    default:return base.ProcessCmdKey(ref message,key);
                }
            }
            protected override void Dispose(bool disposing){base.Dispose(disposing);if(disposing)textFont.Dispose();}
        }
    }
}
