using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Create a simple rectangle element
        var rect = new SvgRectangleElement(doc)
        {
            X = 10, Y = 10,
            Width = 200, Height = 100,
            Fill = new SvgColor("red")
        };

        // Set the colour‑interpolation mode for this element
        // (the property name is `ColorInterpolation` – it accepts the enum)
        rect.ColorInterpolation = ColorInterpolation.LinearRGB;

        // Add the rectangle to the document root
        doc.RootElement.AppendChild(rect);

        // Save the SVG file
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with LinearRGB colour interpolation.");
    }
}
