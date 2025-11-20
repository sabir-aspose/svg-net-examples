using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;   // contains Unit and Length

class Program
{
    static void Main()
    {
        // 8 quarter‑mm = 2 mm
        Length len = Unit.FromQuarterMillimeters(8);

        // Show the created Length
        Console.WriteLine($"Length = {len}");   // prints the value with its unit

        // Use the Length in a simple SVG document (optional)
        var doc = new SvgDocument();
        var rect = new Aspose.Svg.Dom.SvgRectElement(doc);
        rect.X = Unit.FromMillimeters(5);
        rect.Y = Unit.FromMillimeters(5);
        rect.Width = len;          // width = 2 mm (8 quarter‑mm)
        rect.Height = Unit.FromMillimeters(10);
        rect.Fill = new Aspose.Svg.Dom.SvgPaintServer("red");
        doc.RootElement.AppendChild(rect);

        // Save the SVG (optional)
        doc.Save("quarter-mm-example.svg");
    }
}
