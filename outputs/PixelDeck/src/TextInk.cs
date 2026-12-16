using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Text;

namespace PixelDeck {
internal static partial class Program {
    // Normalized font outlines, generated once at build time. Runtime hover
    // bounds use these metrics without launching a process or rendering text.
    static void ExportTextInk(string destination) {
        AddFontResourceEx(Path.Combine(Root,"Fonts","5x5_rounded.ttf"),16,IntPtr.Zero);
        var output=new StringBuilder("-- Generated font ink/advance metrics at96DPI, per point.\nreturn {\n");
        using(var bitmap=new Bitmap(1,1))using(var graphics=Graphics.FromImage(bitmap))
        using(var format=(StringFormat)StringFormat.GenericTypographic.Clone()) {
            format.FormatFlags|=StringFormatFlags.MeasureTrailingSpaces|StringFormatFlags.NoWrap;
            foreach(string name in new[]{"5x5 Rounded","Consolas","Segoe UI"})using(var font=new Font(name,96,FontStyle.Regular,GraphicsUnit.Point)) {
                output.Append("['").Append(name).Append("']={\n");
                for(int code=32;code<256;code++)using(var path=new GraphicsPath()) {
                    string text=((char)code).ToString();path.AddString(text,font.FontFamily,0,128,PointF.Empty,format);
                    RectangleF ink=path.GetBounds();float advance=graphics.MeasureString(text,font,PointF.Empty,format).Width;
                    output.Append('[').Append(code).Append("]={");
                    float[] values={advance,ink.Left,ink.Top,ink.Width,ink.Height};
                    for(int i=0;i<values.Length;i++){if(i>0)output.Append(',');output.Append((values[i]/96f).ToString("0.######",CultureInfo.InvariantCulture));}
                    output.Append("},\n");
                }output.Append("},\n");
            }
        }
        output.Append("}\n");File.WriteAllText(destination,output.ToString(),new UTF8Encoding(false));
    }
}
}
