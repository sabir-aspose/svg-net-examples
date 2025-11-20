using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Create an SVG document
        var doc = new SvgDocument();

        // Add a rectangle to demonstrate the color
        var rect = new SvgRectElement(doc);
        rect.X = new SvgLength(10);
        rect.Y = new SvgLength(10);
        rect.Width = new SvgLength(180);
        rect.Height = new SvgLength(80);

        // Use Color.FromHwba: hue=30°, white=0.2, black=0.1, alpha=0.8 (80% opaque)
        Color hwbColor = Color.FromHwba(30f, 0.2f, 0.1f, 0.8f);

        // Apply the color as the rectangle fill
        rect.Fill = new SvgPaintServer(hwbColor);
        doc.RootElement.AppendChild(rect);

        // Save the SVG to a file
        doc.Save("hwb_color_example.svg");

        Console.WriteLine("SVG created with HWBA color.");
    }
}
