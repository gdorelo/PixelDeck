using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;

namespace PixelDeckSaver {
    internal sealed class Art {
        internal const int Width = 480;
        internal static int Height {get{return 350+(PixelDeckShared.WorldClocks.Rows(DateTimeOffset.UtcNow).Length>0?58:0);}}
        readonly Theme theme;
        readonly string alignment;
        readonly int uiSize;
        internal Art(Theme theme,string alignment="left",int uiSize=100) { this.theme = theme;this.alignment=alignment;this.uiSize=uiSize; }
        Color Ink { get { return theme.Background; } } Color Panel { get { return theme.Panel; } } Color Line { get { return theme.Line; } }
        Color White { get { return theme.Text; } } Color Mint { get { return theme.Accent; } } Color Dim { get { return theme.Muted; } } Color Blue { get { return theme.Rain; } }
        static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-US");
        static readonly Dictionary<char, string[]> Glyphs = CreateGlyphs();
        internal void DrawScreen(Graphics g, Size screen, WeatherData weather, DateTime now, bool overlay) {
            g.Clear(Ink); g.SmoothingMode = SmoothingMode.None; g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            var random = new Random(41);
            for (int i = 0; i < screen.Width * screen.Height / 29000; i++) {
                int x = random.Next(screen.Width), y = random.Next(screen.Height);
                Fill(g, Color.FromArgb(theme.Stars.R + random.Next(18), theme.Stars.G + random.Next(18), theme.Stars.B + random.Next(18)), x, y, 1, 1);
            }
            float fit = Math.Min((screen.Width - 72f) / Width, (screen.Height - 100f) / (Height + 26));
            float zoom = Math.Max(.1f,Math.Min(fit,2*uiSize/100f));
            int x0 = (int)Math.Round((screen.Width - Width * zoom) / 2);
            int y0 = (int)Math.Round((screen.Height - Height * zoom) / 2);
            var state = g.Save();
            g.TranslateTransform(x0, y0); g.ScaleTransform(zoom, zoom);
            DrawPanel(g, weather, now);
            string hint = overlay ? "CTRL + ALT + SHIFT + S TO RETURN" : "MOVE MOUSE OR PRESS A KEY TO RETURN";
            Center(g, hint, 240, Height + 18, 1, theme.Hint);
            g.Restore(state);
        }
        void DrawPanel(Graphics g, WeatherData weather, DateTime now) {
            Fill(g, theme.Shadow, 4, 6, Width - 8, Height - 6);
            Fill(g, Panel, 0, 4, Width, Height - 8); Fill(g, Panel, 4, 0, Width - 8, Height);
            Fill(g, Line, 4, 0, Width - 8, 1); Fill(g, Line, 4, Height - 1, Width - 8, 1);
            Fill(g, Line, 0, 4, 1, Height - 8); Fill(g, Line, Width - 1, 4, 1, Height - 8);
            Fill(g, Mint, 4, 0, 44, 2); Fill(g, Mint, 0, 4, 2, 15);
            Fill(g, Mint, Width - 48, Height - 2, 44, 2); Fill(g, Mint, Width - 2, Height - 19, 2, 15);
            Aligned(g, "LOCAL TIME", 24, 24, 232, 1, Dim);
            Right(g, weather.CityName+", "+weather.Country, 456, 24, 1, Mint);
            Text(g, PixelDeckShared.WorldClocks.LocalTime(now), 24, 55, PixelDeckShared.WorldClocks.Load().TwelveHour?5:8, White);
            Aligned(g, now.ToString("ddd / dd MMMM yyyy", English).ToUpperInvariant(), 26, 126, 232, 1, Dim);
            Fill(g, Line, 285, 54, 1, 80);
            bool current = weather.UpdatedUtc != DateTime.MinValue;
            if (current) {
                Icon(g, weather.Code, weather.Daytime, 310, 52);
                Temperature(g, weather.Temperature, 359, 59, 4, White, true);
                Center(g, WeatherStore.Condition(weather.Code), 377, 108, 1, White);
                Center(g, "FEELS " + Math.Round(weather.FeelsLike).ToString("0", English) + "~C", 377, 127, 1, Dim);
            } else { Center(g, "WEATHER", 376, 75, 1, Dim); Center(g, "CONNECTING...", 376, 99, 1, White); }
            var zones=PixelDeckShared.WorldClocks.Rows(new DateTimeOffset(now));int extra=zones.Length>0?58:0;
            if(zones.Length>0){int count=(int)Math.Ceiling(zones.Length/2.0);for(int i=0;i<zones.Length;i++){int col=i/count,row=i%count;int x=24+col*228,y=152+row*16;Text(g,zones[i].Label,x,y,1,Dim);Right(g,zones[i].Time+(zones[i].Day==""?"":" "+zones[i].Day),x+204,y,1,White);}}
            Fill(g, Line, 24, 155+extra, 432, 1);
            Aligned(g, "SEVEN DAY FORECAST", 24, 172+extra, 280, 1, Mint);
            Right(g, "HIGH / LOW", 456, 172+extra, 1, Dim);
            DateTime today = DateTime.UtcNow.AddSeconds(weather.UtcOffsetSeconds).Date;
            for (int i = 0; i < 7; i++) {
                int x = 24 + i * 62, center = x + 30;
                if (i == 0) { Fill(g, theme.DayFill, x - 3, 193+extra, 62, 119); Fill(g, theme.DayLine, x - 3, 193+extra, 62, 1); }
                DayWeather day = i < weather.Days.Length ? weather.Days[i] : null;
                DateTime date = day == null ? today.AddDays(i) : day.Date;
                Center(g, date == today ? "TODAY" : date.ToString("ddd", English).ToUpperInvariant(), center, 202+extra, 1, i == 0 ? Mint : White);
                Center(g, date.ToString("dd/MM", English), center, 215+extra, 1, Dim);
                if (day != null) {
                    Icon(g, day.Code, true, center - 16, 232+extra);
                    string high = Math.Round(day.High).ToString("0", English) + "~";
                    Center(g, high, center, 271+extra, 2, White);
                    Center(g, Math.Round(day.Low).ToString("0", English) + "~", center, 291+extra, 1, Dim);
                    Center(g, day.Rain.HasValue ? day.Rain.Value.ToString(English) + "%" : "--%", center, 306+extra, 1, Blue);
                } else { Center(g, "--", center, 266+extra, 2, Dim); }
            }
            string footer;
            if (!current) footer = "OPEN-METEO / WAITING FOR WEATHER";
            else {
                TimeSpan age = DateTime.UtcNow - weather.UpdatedUtc;
                footer = "OPEN-METEO / " + (age.TotalMinutes >= 60 ? "SAVED " : "UPDATED ") + weather.UpdatedUtc.ToLocalTime().ToString("HH:mm", English);
                if (age.TotalHours >= 24) footer = "OPEN-METEO / OFFLINE - SAVED FORECAST";
            }
            Center(g, footer, 240, 331+extra, 1, Dim);
        }
        void Aligned(Graphics g,string text,int x,int y,int width,int scale,Color color) {
            int used=TextWidth(text,scale);if(alignment=="center")x+=(width-used)/2;else if(alignment=="right")x+=width-used;
            Text(g,text,x,y,scale,color);
        }
        static void Temperature(Graphics g, double value, int x, int y, int scale, Color color, bool unit) {
            string number = Math.Round(value).ToString("0", English);
            // The small raised ring is a drawn degree mark, independent of a font's symbol support.
            Text(g, number, x, y, scale, color);
            int end = x + TextWidth(number, scale) + 3;
            Fill(g, color, end, y, 5, 1); Fill(g, color, end, y + 4, 5, 1); Fill(g, color, end, y + 1, 1, 3); Fill(g, color, end + 4, y + 1, 1, 3);
            if (unit) Text(g, "C", end + 9, y + 2, 2, color);
        }
        void Icon(Graphics g, int code, bool day, int x, int y,bool transparent=false) {
            var state = g.Save(); g.TranslateTransform(x, y);
            bool clear = code == 0, partly = code == 1 || code == 2;
            if (clear || partly) {
                if (day) {
                    Color gold = theme.Sun, light = theme.Sunlight;
                    Fill(g, gold, 10, 7, 12, 18); Fill(g, gold, 7, 10, 18, 12); Fill(g, light, 10, 10, 9, 9);
                    Fill(g, gold, 15, 1, 2, 3); Fill(g, gold, 15, 28, 2, 3); Fill(g, gold, 1, 15, 3, 2); Fill(g, gold, 28, 15, 3, 2);
                    Fill(g, gold, 5, 5, 3, 3); Fill(g, gold, 24, 5, 3, 3); Fill(g, gold, 5, 24, 3, 3); Fill(g, gold, 24, 24, 3, 3);
                } else {
                    Fill(g, Blue, 10, 4, 12, 24); Fill(g, Blue, 6, 8, 20, 16);
                    var mode=g.CompositingMode;if(transparent)g.CompositingMode=CompositingMode.SourceCopy;
                    Fill(g, transparent?Color.Transparent:Panel, 16, 3, 12, 17); Fill(g, transparent?Color.Transparent:Panel, 22, 7, 7, 17);g.CompositingMode=mode;
                    Fill(g, White, 8, 10, 3, 11); Fill(g, White, 11, 6, 4, 4);
                }
            }
            if (!clear) {
                Color shadow = theme.CloudShadow, cloud = theme.Cloud, top = theme.CloudLight;
                int shift = partly ? 3 : 0;
                Fill(g, shadow, 3, 14 + shift, 27, 10); Fill(g, shadow, 7, 9 + shift, 10, 15); Fill(g, shadow, 17, 12 + shift, 8, 12);
                Fill(g, cloud, 2, 12 + shift, 26, 10); Fill(g, cloud, 6, 7 + shift, 10, 15); Fill(g, cloud, 16, 10 + shift, 8, 12);
                Fill(g, top, 7, 8 + shift, 8, 3); Fill(g, top, 3, 13 + shift, 6, 3); Fill(g, top, 17, 11 + shift, 6, 3);
                if (code == 45 || code == 48) { Fill(g, Dim, 2, 26, 24, 1); Fill(g, Dim, 7, 29, 24, 1); }
                else if (code >= 95) { Fill(g, theme.Sun, 16, 21, 5, 5); Fill(g, theme.Sun, 13, 25, 6, 3); Fill(g, theme.Sun, 12, 28, 3, 4); }
                else if (code >= 71 && code <= 77 || code == 85 || code == 86) { for (int n = 0; n < 3; n++) { Fill(g, White, 5 + n * 9, 26, 1, 5); Fill(g, White, 3 + n * 9, 28, 5, 1); } }
                else if (code >= 51) { for (int n = 0; n < 3; n++) { Fill(g, Blue, 6 + n * 8, 25, 2, 3); Fill(g, Blue, 5 + n * 8, 28, 2, 3); } }
            }
            g.Restore(state);
        }
        internal static void ExportWeatherIcons(string root) {
            int[] codes={0,1,2,3,45,48,51,53,55,56,57,61,63,65,66,67,71,73,75,77,80,81,82,85,86,95,96,99};
            foreach(Theme theme in Themes.All){string folder=Path.Combine(root,theme.Id);Directory.CreateDirectory(folder);var art=new Art(theme);
                foreach(int code in codes)foreach(bool day in new[]{false,true})foreach(int size in new[]{24,48}){
                    using(var bitmap=new Bitmap(size,size))using(var graphics=Graphics.FromImage(bitmap)){
                        graphics.Clear(Color.Transparent);graphics.SmoothingMode=SmoothingMode.None;graphics.ScaleTransform(size/32f,size/32f);art.Icon(graphics,code,day,0,0,true);
                        bitmap.Save(Path.Combine(folder,code+"-"+(day?"d":"n")+"-"+size+".png"),System.Drawing.Imaging.ImageFormat.Png);
                    }
                }
            }
        }
        static void Fill(Graphics g, Color color, int x, int y, int width, int height) { using (var brush = new SolidBrush(color)) g.FillRectangle(brush, x, y, width, height); }
        static int TextWidth(string text, int scale) { return Math.Max(0, text.Length * 6 - 1) * scale; }
        static void Center(Graphics g, string text, int center, int y, int scale, Color color) { Text(g, text, center - TextWidth(text, scale) / 2, y, scale, color); }
        static void Right(Graphics g, string text, int edge, int y, int scale, Color color) { Text(g, text, edge - TextWidth(text, scale), y, scale, color); }
        static void Text(Graphics g, string text, int x, int y, int scale, Color color) {
            using (var brush = new SolidBrush(color)) foreach (char letter in text.ToUpperInvariant()) {
                string[] rows; if (!Glyphs.TryGetValue(letter, out rows)) rows = Glyphs[' '];
                for (int row = 0; row < rows.Length; row++) for (int col = 0; col < rows[row].Length; col++) if (rows[row][col] == '1') g.FillRectangle(brush, x + col * scale, y + row * scale, scale, scale);
                x += 6 * scale;
            }
        }
        static Dictionary<char, string[]> CreateGlyphs() {
            var glyphs = new Dictionary<char, string[]>();
            string[] values = {
                "A:01110/10001/10001/11111/10001/10001/10001", "B:11110/10001/10001/11110/10001/10001/11110", "C:01111/10000/10000/10000/10000/10000/01111",
                "D:11110/10001/10001/10001/10001/10001/11110", "E:11111/10000/10000/11110/10000/10000/11111", "F:11111/10000/10000/11110/10000/10000/10000",
                "G:01111/10000/10000/10111/10001/10001/01111", "H:10001/10001/10001/11111/10001/10001/10001", "I:11111/00100/00100/00100/00100/00100/11111",
                "J:00111/00010/00010/00010/10010/10010/01100", "K:10001/10010/10100/11000/10100/10010/10001", "L:10000/10000/10000/10000/10000/10000/11111",
                "M:10001/11011/10101/10101/10001/10001/10001", "N:10001/11001/10101/10011/10001/10001/10001", "O:01110/10001/10001/10001/10001/10001/01110",
                "P:11110/10001/10001/11110/10000/10000/10000", "Q:01110/10001/10001/10001/10101/10010/01101", "R:11110/10001/10001/11110/10100/10010/10001",
                "S:01111/10000/10000/01110/00001/00001/11110", "T:11111/00100/00100/00100/00100/00100/00100", "U:10001/10001/10001/10001/10001/10001/01110",
                "V:10001/10001/10001/10001/10001/01010/00100", "W:10001/10001/10001/10101/10101/10101/01010", "X:10001/10001/01010/00100/01010/10001/10001",
                "Y:10001/10001/01010/00100/00100/00100/00100", "Z:11111/00001/00010/00100/01000/10000/11111",
                "0:01110/10001/10011/10101/11001/10001/01110", "1:00100/01100/00100/00100/00100/00100/01110", "2:01110/10001/00001/00010/00100/01000/11111",
                "3:11110/00001/00001/01110/00001/00001/11110", "4:00010/00110/01010/10010/11111/00010/00010", "5:11111/10000/10000/11110/00001/00001/11110",
                "6:01110/10000/10000/11110/10001/10001/01110", "7:11111/00001/00010/00100/01000/01000/01000", "8:01110/10001/10001/01110/10001/10001/01110",
                "9:01110/10001/10001/01111/00001/00001/01110", "::00000/00100/00100/00000/00100/00100/00000", "-:00000/00000/00000/11111/00000/00000/00000",
                "/:00001/00001/00010/00100/01000/10000/10000", ".:00000/00000/00000/00000/00000/00100/00100", ",:00000/00000/00000/00000/00100/00100/01000",
                "+:00000/00100/00100/11111/00100/00100/00000", "%:11001/11010/00010/00100/01000/01011/10011", "~:01100/10010/10010/01100/00000/00000/00000", " :00000/00000/00000/00000/00000/00000/00000"
            };
            foreach (string value in values) glyphs.Add(value[0], value.Substring(2).Split('/'));
            return glyphs;
        }
    }
}
