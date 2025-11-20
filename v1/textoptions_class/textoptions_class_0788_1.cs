using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create rendering options and enable text hinting
        var renderOpts = new ImageRenderingOptions();
        renderOpts.Text.UseHinting = true;          // ← enable hinting

        // 3. Create an image device (e.g., PNG) with the options
        using (var device = new ImageDevice("output.png", renderOpts))
        {
            // 4. Render the SVG onto the device
            svgDoc.Render(device);
        }

        Console.WriteLine("SVG rendered with text hinting enabled.");
    }
}
