using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Create an OK‑LAB colour: L = 0.55, a = 0.10, b = -0.12
        Color oklabColor = Color.FromOklab(0.55f, 0.10f, -0.12f);

        // Show the colour as an RGBA string
        Console.WriteLine("OKLAB colour as RGBA: " + oklabColor.ToString());

        // Build a tiny SVG that uses the colour as a rectangle fill
        var doc = new SvgDocument();
        var rect = new Aspose.Svg.Dom.SvgRectElement(doc)
        {
            X = new SvgLength(10),
            Y = new SvgLength(10),
            Width = new SvgLength(80),
            Height = new SvgLength(80),
            Fill = oklabColor
        };
        doc.RootElement.AppendChild(rect);

        // Save the SVG (optional)
        doc.Save("oklab_example.svg");
    }
}
