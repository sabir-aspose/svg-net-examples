using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Create image‑rendering options and set a higher horizontal DPI
        var imgOpts = new ImageRenderingOptions
        {
            // 600 dpi horizontally (vertical keeps the default 300 dpi)
            HorizontalResolution = new Resolution(600, 300)
        };

        // 3. Render the SVG to a PNG file using the options
        var renderer = new ImageRenderer(doc, imgOpts);
        renderer.Save("output.png");

        Console.WriteLine("Rendered with 600 dpi horizontal resolution.");
    }
}
