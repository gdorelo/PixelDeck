using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PixelDeckSaver {
    internal sealed class CitiesDialog : Form {
        readonly Theme theme=Themes.Get(Program.LoadSettings().Theme);
        readonly ListBox saved=new ListBox(),results=new ListBox();
        readonly TextBox query=new TextBox();
        readonly Label status=new Label();
        readonly Button search=new Button(),add=new Button(),use=new Button(),remove=new Button();
        int searchSerial;
        internal CitiesDialog() {
            Text="PixelDeck / Weather cities";StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(720,430);
            FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;Font=new Font("Segoe UI",9);
            BackColor=theme.WidgetPanel;ForeColor=theme.WidgetText;
            LabelAt("SAVED CITIES",20,18,240);LabelAt("FIND A CITY",280,18,420);
            saved.SetBounds(20,48,240,278);results.SetBounds(280,94,420,232);
            foreach(var list in new[]{saved,results}){list.BackColor=theme.Panel;list.ForeColor=theme.WidgetText;list.BorderStyle=BorderStyle.FixedSingle;list.HorizontalScrollbar=true;list.IntegralHeight=false;Controls.Add(list);}
            query.SetBounds(280,48,326,28);query.BackColor=theme.Panel;query.ForeColor=theme.WidgetText;query.BorderStyle=BorderStyle.FixedSingle;Controls.Add(query);
            ButtonAt(search,"SEARCH",616,46,84);ButtonAt(add,"ADD CITY",280,340,130);ButtonAt(use,"USE CITY",20,340,114);ButtonAt(remove,"REMOVE",144,340,116);
            add.Enabled=false;use.Enabled=false;remove.Enabled=false;
            status.SetBounds(20,382,680,32);status.ForeColor=theme.WidgetMuted;Controls.Add(status);
            search.Click+=(s,e)=>Search();query.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Search();}};
            results.SelectedIndexChanged+=(s,e)=>add.Enabled=results.SelectedItem!=null;
            saved.SelectedIndexChanged+=(s,e)=>{use.Enabled=saved.SelectedItem!=null;remove.Enabled=saved.Items.Count>1 && saved.SelectedItem!=null;};
            add.Click+=(s,e)=>{var city=results.SelectedItem as WeatherCity;if(city==null)return;Cities.Add(city);ReloadSaved();status.Text="Added "+city.Name+". The current city is unchanged.";};
            use.Click+=(s,e)=>UseCity();saved.DoubleClick+=(s,e)=>UseCity();
            remove.Click+=(s,e)=>{var city=saved.SelectedItem as WeatherCity;if(city==null)return;try{Cities.Remove(city.Id);ReloadSaved();status.Text="City removed.";}catch(Exception error){status.Text=error.Message;}};
            Shown+=(s,e)=>query.Focus();FormClosed+=(s,e)=>searchSerial++;
            ReloadSaved();status.Text="Search a city, optionally followed by its country. Weather: Open-Meteo / locations: GeoNames.";
        }
        void LabelAt(string text,int x,int y,int width){var label=new Label{Text=text,ForeColor=theme.Accent,Font=new Font("Consolas",10,FontStyle.Bold)};label.SetBounds(x,y,width,24);Controls.Add(label);}
        void ButtonAt(Button button,string text,int x,int y,int width){button.Text=text;button.SetBounds(x,y,width,32);button.FlatStyle=FlatStyle.Flat;button.FlatAppearance.BorderColor=theme.WidgetBorder;button.BackColor=theme.Panel;button.ForeColor=theme.Accent;PixelDeckUi.UiFades.Attach(button,theme.Panel,theme.WidgetActive,theme.WidgetBorder,theme.Accent);Controls.Add(button);}
        void ReloadSaved(){var catalog=Cities.Load();saved.BeginUpdate();saved.Items.Clear();foreach(var city in catalog.Cities){int index=saved.Items.Add(city);if(city.Id==catalog.Selected)saved.SelectedIndex=index;}saved.EndUpdate();}
        void UseCity(){var city=saved.SelectedItem as WeatherCity;if(city==null)return;Cities.Select(city.Id);DialogResult=DialogResult.OK;Close();}
        async void Search(){
            string text=query.Text.Trim();if(text.Length<2){status.Text="Type at least two characters.";return;}
            int serial=++searchSerial;search.Enabled=false;status.Text="Searching...";
            try{WeatherCity[] matches=await Task.Run(()=>Cities.Search(text));if(IsDisposed || serial!=searchSerial)return;
                results.Items.Clear();foreach(var city in matches)results.Items.Add(city);status.Text=matches.Length==0?"No cities found. Try the city and country.":"Choose the matching city and add it to your saved list.";
            }catch(Exception){if(!IsDisposed && serial==searchSerial)status.Text="Search could not connect. Your saved cities are unchanged.";}
            finally{if(!IsDisposed && serial==searchSerial)search.Enabled=true;}
        }
    }
}
