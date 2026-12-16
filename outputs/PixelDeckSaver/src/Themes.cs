using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;

namespace PixelDeckSaver {
    internal sealed class Theme {
        internal readonly string Id, Name;
        internal readonly Color Background, Panel, Line, Text, Accent, Muted, Rain, Hint, Shadow, DayFill, DayLine, Stars;
        internal readonly Color Sun, Sunlight, CloudShadow, Cloud, CloudLight;
        internal readonly Color WidgetPanel, WidgetBorder, WidgetText, WidgetMuted, WidgetActive, WidgetActiveBorder;
        internal Theme(string id, string name, string[] colors) {
            Id = id; Name = name; int i = 0;
            Background = Parse(colors[i++]); Panel = Parse(colors[i++]); Line = Parse(colors[i++]); Text = Parse(colors[i++]);
            Accent = Parse(colors[i++]); Muted = Parse(colors[i++]); Rain = Parse(colors[i++]); Hint = Parse(colors[i++]);
            Shadow = Parse(colors[i++]); DayFill = Parse(colors[i++]); DayLine = Parse(colors[i++]); Stars = Parse(colors[i++]);
            Sun = Parse(colors[i++]); Sunlight = Parse(colors[i++]); CloudShadow = Parse(colors[i++]); Cloud = Parse(colors[i++]); CloudLight = Parse(colors[i++]);
            WidgetPanel = Parse(colors[i++]); WidgetBorder = Parse(colors[i++]); WidgetText = Parse(colors[i++]); WidgetMuted = Parse(colors[i++]);
            WidgetActive = Parse(colors[i++]); WidgetActiveBorder = Parse(colors[i++]);
        }
        static Color Parse(string hex) { return ColorTranslator.FromHtml("#" + hex); }
        internal static string Rgb(Color color) { return color.R + "," + color.G + "," + color.B; }
    }
    internal static class Themes {
        // Background, panel, line, text, accent, muted, precipitation, hint, shadow, today fill,
        // today line, stars, sun, sunlight, cloud shadow/base/light, then the six widget roles.
        internal static readonly Theme[] All = {
            new Theme("space-moss", "Space Moss", new[] {
                "070C11", "0C141B", "253941", "E5F1F0", "8EEFC2", "758F99", "79B9D9", "425863",
                "03070B", "112425", "3D7060", "182B30", "F2C360", "FFE092", "3D5668", "A1BDC8", "D7E8EA",
                "0C1218", "33424D", "EBF3F9", "90A3B0", "142925", "457563"
            }),
            new Theme("codex-graphite", "Codex Graphite", new[] {
                "10141C", "13191E", "30383E", "C6C3BA", "D1C49D", "91948F", "9EADBE", "666D70",
                "090C11", "272B2C", "77715D", "272C31", "CAB688", "E4D7B4", "4E585F", "9CA8AE", "CBD2D1",
                "13191E", "343C42", "C6C3BA", "969994", "2C2E2C", "77715D"
            }),
            new Theme("twilight-arcade", "Twilight Arcade", new[] {
                "0F1224", "191F35", "454F70", "E4E0F2", "F1BB9E", "8990AE", "B7ACE5", "626B92",
                "080C19", "2F2A44", "8A739C", "242945", "F2BD82", "FFE0B5", "50587B", "9DA9CA", "D7DFF2",
                "151A2E", "394361", "E4E0F2", "A5A8C5", "2C2944", "AD859C"
            }),
            new Theme("ember-terminal", "Ember Terminal", new[] {
                "15110F", "261E19", "634A3C", "EEE2D5", "EBAE75", "9E8879", "B4C2BE", "746154",
                "0B0807", "38291F", "9B714F", "30231C", "E9AE68", "FFDBA0", "66584E", "B8ADA0", "E9DFCF",
                "201916", "594337", "EDDFD0", "B09C8C", "392A20", "AB805A"
            }),
            new Theme("rose-quartz", "Rose Quartz", new[] {
                "190F1B","2A1A2C","68466B","F4E2F0","E9A5CB","A988A9","C1ACEC","765A7E",
                "0D0810","3B2540","A56B98","302035","EDC09A","FFE6C8","69556F","BBA2BF","F0DCEC",
                "241625","5C3C61","F2E0EE","B99BBC","40253E","B77CA5"
            }),
            new Theme("cobalt-dusk", "Cobalt Dusk", new[] {
                "0B1024","151E3D","3B558C","E0E9FC","9DADF7","8294BE","86D3E0","4F6595",
                "060A17","1C3150","6588BE","1B2C4A","E7C37F","FFE7B2","40557A","9AB6DC","D8E7FC",
                "111B35","354D7B","DCE8FC","96ABD1","23375A","6E8DC9"
            }),
            new Theme("solar-grove", "Solar Grove", new[] {
                "14170E","242A18","58623C","EBEBD6","D2CC85","929B79","A0C9B3","69744D",
                "0A0D07","303B24","89925B","28321D","E3BE70","FFE2A2","53634A","ADBA98","E0E8C8",
                "1D2315","4C5933","E7EBD2","A5B18D","343E24","9AA566"
            }),
            new Theme("glacier-night", "Glacier Night", new[] {
                "0B1520", "162635", "3A5B70", "E3F1F7", "8DCEDB", "7E99AD", "A5B9EC", "506F87",
                "060D15", "193741", "568C9A", "192E40", "D9BF8C", "F8E2B8", "405D78", "9AB7CB", "D8EAF5",
                "101F2C", "314D63", "DBEDF4", "94AFBF", "1A3540", "588B9B"
            })
        };
        internal static Theme Find(string id) { foreach (Theme theme in All) if (theme.Id == id) return theme; return null; }
        internal static Theme Get(string id) { return Find(id) ?? All[0]; }
        internal static Theme Require(string id) { Theme theme = Find(id); if (theme == null) throw new ArgumentException("Choose "+string.Join(", ",Array.ConvertAll(All,t=>t.Id))+"."); return theme; }
        internal static string SignalName(int pid) { return Program.EventName + ".Theme." + pid; }
        static void Signal(int pid) {
            try { using (var handle = EventWaitHandle.OpenExisting(SignalName(pid))) handle.Set(); }
            catch (WaitHandleCannotBeOpenedException) { }
        }
        internal static void Notify() {
            int own=System.Diagnostics.Process.GetCurrentProcess().Id;Signal(own);
            foreach(var process in System.Diagnostics.Process.GetProcessesByName("PixelDeckSaver"))using(process)if(process.Id!=own)Signal(process.Id);
        }
        internal static void ExportWidget(string path) {
            var text = new StringBuilder("-- Generated by Themes.cs during Build.ps1. All suite surfaces use the same palette source.\nreturn {\n  order={");
            foreach(Theme theme in All)text.Append("'").Append(theme.Id).Append("',");text.Append("},\n");
            foreach (Theme theme in All) {
                text.Append("  ['").Append(theme.Id).Append("']={name='").Append(theme.Name).Append("'");
                var colors = new Dictionary<string, Color> {
                    {"panel",theme.WidgetPanel},{"border",theme.WidgetBorder},{"text",theme.WidgetText},{"muted",theme.WidgetMuted},
                    {"accent",theme.Accent},{"active",theme.WidgetActive},{"activeBorder",theme.WidgetActiveBorder}
                };
                foreach (var color in colors) text.Append(",").Append(color.Key).Append("='").Append(Theme.Rgb(color.Value)).Append("'");
                text.Append(",map={");
                foreach (var color in DeckColors(theme)) text.Append("['").Append(color.Key).Append("']='").Append(color.Value).Append("',");
                text.Append("}},\n");
            }
            text.Append("}\n"); File.WriteAllText(Path.GetFullPath(path), text.ToString(), new UTF8Encoding(false));
            var entries = new Dictionary<string, object>();
            foreach (Theme theme in All) entries[theme.Id] = new { name=theme.Name,panel=Theme.Rgb(theme.WidgetPanel),border=Theme.Rgb(theme.WidgetBorder),text=Theme.Rgb(theme.WidgetText),muted=Theme.Rgb(theme.WidgetMuted),accent=Theme.Rgb(theme.Accent),active=Theme.Rgb(theme.WidgetActive) };
            File.WriteAllText(Path.ChangeExtension(path,"json"),Program.Json.Serialize(entries),new UTF8Encoding(false));
        }
        static Dictionary<string,string> DeckColors(Theme theme) {
            var graphite = new Dictionary<string,string> {
                {"9,14,20","16,20,28"},{"12,18,24","19,25,30"},{"14,20,26","22,28,34"},{"26,43,40","41,43,39"},
                {"51,66,77","52,60,66"},{"65,84,98","60,67,74"},{"111,196,166","185,174,139"},{"142,239,194","209,196,157"},
                {"235,243,249","198,195,186"},{"255,255,255","200,197,188"},{"139,159,171","149,151,146"},{"125,140,150","125,129,128"},
                {"65,72,82","65,69,74"},{"90,107,118","104,110,114"},{"225,245,236","220,210,179"},{"42,56,66","54,61,66"},
                {"23,35,44","29,36,43"},{"144,163,176","150,153,148"},{"20,41,37","44,46,44"},{"69,117,99","119,113,93"},{"132,137,144","122,126,123"}
            };
            if (theme.Id=="space-moss") { var original=new Dictionary<string,string>();foreach(var pair in graphite) original[pair.Key]=pair.Key;return original; }
            if(theme.Id=="twilight-arcade")return new Dictionary<string,string>{
                {"9,14,20","15,18,36"},{"12,18,24","21,26,46"},{"14,20,26","25,31,53"},{"26,43,40","47,42,68"},
                {"51,66,77","57,67,97"},{"65,84,98","69,79,112"},{"111,196,166","205,155,161"},{"142,239,194","241,187,158"},
                {"235,243,249","228,224,242"},{"255,255,255","239,232,246"},{"139,159,171","163,166,194"},{"125,140,150","137,144,174"},
                {"65,72,82","75,81,112"},{"90,107,118","113,121,153"},{"225,245,236","247,218,202"},{"42,56,66","61,67,96"},
                {"23,35,44","31,38,62"},{"144,163,176","165,168,197"},{"20,41,37","44,41,68"},{"69,117,99","173,133,156"},{"132,137,144","119,123,147"}
            };
            if(theme.Id=="ember-terminal")return new Dictionary<string,string>{
                {"9,14,20","21,17,15"},{"12,18,24","32,25,22"},{"14,20,26","38,30,25"},{"26,43,40","56,41,31"},
                {"51,66,77","89,67,55"},{"65,84,98","99,74,60"},{"111,196,166","200,150,103"},{"142,239,194","235,174,117"},
                {"235,243,249","237,223,208"},{"255,255,255","250,235,217"},{"139,159,171","169,147,130"},{"125,140,150","158,136,121"},
                {"65,72,82","83,67,57"},{"90,107,118","116,97,84"},{"225,245,236","252,216,176"},{"42,56,66","70,53,43"},
                {"23,35,44","45,34,28"},{"144,163,176","176,156,140"},{"20,41,37","57,42,32"},{"69,117,99","171,128,90"},{"132,137,144","131,118,109"}
            };
            if(theme.Id=="glacier-night")return new Dictionary<string,string>{
                {"9,14,20","11,21,32"},{"12,18,24","16,31,44"},{"14,20,26","22,38,53"},{"26,43,40","25,55,65"},
                {"51,66,77","49,77,99"},{"65,84,98","58,91,112"},{"111,196,166","116,173,191"},{"142,239,194","141,206,219"},
                {"235,243,249","219,237,244"},{"255,255,255","238,248,252"},{"139,159,171","142,169,189"},{"125,140,150","126,153,173"},
                {"65,72,82","58,79,99"},{"90,107,118","80,111,135"},{"225,245,236","190,228,236"},{"42,56,66","41,67,87"},
                {"23,35,44","27,46,63"},{"144,163,176","148,175,191"},{"20,41,37","26,53,64"},{"69,117,99","88,139,155"},{"132,137,144","105,127,145"}
            };
            if(theme.Id=="codex-graphite")return graphite;
            Func<Color,Color,double,string> blend=(a,b,t)=>Theme.Rgb(Color.FromArgb((int)(a.R+(b.R-a.R)*t),(int)(a.G+(b.G-a.G)*t),(int)(a.B+(b.B-a.B)*t)));
            return new Dictionary<string,string>{
                {"9,14,20",Theme.Rgb(theme.Background)},{"12,18,24",Theme.Rgb(theme.WidgetPanel)},{"14,20,26",Theme.Rgb(theme.Panel)},{"26,43,40",Theme.Rgb(theme.DayFill)},
                {"51,66,77",Theme.Rgb(theme.WidgetBorder)},{"65,84,98",Theme.Rgb(theme.Line)},{"111,196,166",blend(theme.Accent,theme.WidgetPanel,.15)},{"142,239,194",Theme.Rgb(theme.Accent)},
                {"235,243,249",Theme.Rgb(theme.WidgetText)},{"255,255,255",blend(theme.Text,Color.White,.35)},{"139,159,171",blend(theme.WidgetMuted,theme.WidgetText,.08)},{"125,140,150",Theme.Rgb(theme.Muted)},
                {"65,72,82",blend(theme.Line,theme.Panel,.3)},{"90,107,118",Theme.Rgb(theme.Hint)},{"225,245,236",blend(theme.Accent,theme.Text,.6)},{"42,56,66",blend(theme.Panel,theme.Line,.35)},
                {"23,35,44",blend(theme.Panel,theme.Background,.3)},{"144,163,176",Theme.Rgb(theme.WidgetMuted)},{"20,41,37",Theme.Rgb(theme.WidgetActive)},{"69,117,99",Theme.Rgb(theme.WidgetActiveBorder)},{"132,137,144",blend(theme.Muted,theme.Panel,.22)}
            };
        }
    }
}
