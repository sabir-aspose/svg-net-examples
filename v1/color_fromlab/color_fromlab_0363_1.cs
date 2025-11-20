using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Create a color in LAB space (L=70, a=20, b=30)
        Color labColor = Color.FromLab(70f, 20f, 30f);

        // 2. Build a simple SVG document with a rectangle using that color
        var document = new SvgDocument();
        var rect = new Aspose.Svg.Dom.SvgRectElement
        {
            X = new SvgLength(10),
            Y = new SvgLength(10),
            Width = new SvgLength(180),
            Height = new SvgLength(80),
            Fill = new SvgPaint(labColor)   // apply the LAB color as fill
        };
        document.RootElement.AppendChild(rect);

        // 3. Save the SVG to a file (or stream)
        document.Save("LabColorExample.svg");

        // 4. Optional: show the color as a string (RGBA representation)
        Console.WriteLine($"Created color: {labColor}");
    }
}
