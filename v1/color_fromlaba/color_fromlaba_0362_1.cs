using System;
using Aspose.Svg.Drawing;          // Color class lives here
using Aspose.Svg;                  // Core SVG classes

class Program
{
    static void Main()
    {
        // Create a color in LAB space with 50% opacity
        // L = 70 (light), a = 20 (slightly red), b = -30 (slightly blue)
        Color labAlpha = Color.FromLaba(70f, 20f, -30f, 0.5f);

        // Show the RGBA representation
        Console.WriteLine("Created color: " + labAlpha.ToString());

        // Use the color in a simple SVG document (optional)
        var doc = new SvgDocument();
        var rect = new Aspose.Svg.Dom.SvgRectElement(doc);
        rect.X = new SvgLength(10);
        rect.Y = new SvgLength(10);
        rect.Width = new SvgLength(100);
        rect.Height = new SvgLength(50);
        rect.Fill = new SvgPaint(labAlpha);   // apply the LAB‑A color
        doc.RootElement.AppendChild(rect);

        // Save the SVG (demonstrates that the color works)
        doc.Save("labAlphaRect.svg");
    }
}
