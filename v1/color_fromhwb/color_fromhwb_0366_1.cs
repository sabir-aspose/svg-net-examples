using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // Create a colour from HWB values:
        // hue = 30°, whiteness = 0.2 (20 %), blackness = 0.1 (10 %)
        Color hwbColor = Color.FromHwb(30f, 0.2f, 0.1f);

        // Show the resulting RGBA values
        Console.WriteLine("HWB colour as RGBA: " + hwbColor.ToString());

        // (Optional) use the colour in an SVG document, e.g. as a fill colour.
        // var svgDoc = new SvgDocument();
        // var rect = new SvgRectangleElement();
        // rect.Fill = new SvgPaintServer(hwbColor);
        // svgDoc.Root.AppendChild(rect);
        // svgDoc.Save("output.svg");
    }
}
