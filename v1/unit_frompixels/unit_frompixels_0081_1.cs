using System;
using Aspose.Svg.Drawing;          // contains Unit and Length
using Aspose.Svg;                  // core SVG classes

class Program
{
    static void Main()
    {
        // 1. Create a Length of 120 pixels
        Length width = Unit.FromPixels(120);

        // 2. Build a simple SVG document and apply the Length
        var doc = new SvgDocument();
        var rect = doc.CreateElement<SvgRectElement>();
        rect.X = Unit.FromPixels(10);      // x‑position = 10 px
        rect.Y = Unit.FromPixels(20);      // y‑position = 20 px
        rect.Width = width;                // width = 120 px
        rect.Height = Unit.FromPixels(80);
        rect.Fill = new SvgPaint("steelblue");
        doc.Root.AppendChild(rect);

        // 3. Save the SVG (or just inspect the Length)
        doc.Save("example.svg");
        Console.WriteLine($"Rectangle width set to {width.Value} px");
    }
}
