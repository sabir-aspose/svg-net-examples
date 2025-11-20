using System;
using Aspose.Svg.Drawing;          // Color class lives here
using Aspose.Svg;                  // Core SVG types (optional for this demo)

class Program
{
    static void Main()
    {
        // OK‑LAB values: lightness = 0.6, a = 0.1, b = -0.05, 50 % opacity
        Color okLabColor = Color.FromOklaba(0.6f, 0.1f, -0.05f, 0.5f);

        // Show the colour as an RGBA string (human‑readable)
        Console.WriteLine("Created colour: " + okLabColor.ToString());

        // Example of using the colour in an SVG rectangle (optional)
        var svgDoc = new Aspose.Svg.SvgDocument();
        var rect = new Aspose.Svg.Dom.SvgRectElement(svgDoc);
        rect.X = new Aspose.Svg.Dom.SvgLength(10);
        rect.Y = new Aspose.Svg.Dom.SvgLength(10);
        rect.Width = new Aspose.Svg.Dom.SvgLength(100);
        rect.Height = new Aspose.Svg.Dom.SvgLength(50);
        rect.Fill = new Aspose.Svg.Dom.SvgPaintServer(okLabColor);
        svgDoc.RootElement.AppendChild(rect);

        // Save the SVG (you can open it in any browser to see the colour)
        svgDoc.Save("oklab-rectangle.svg");
    }
}
