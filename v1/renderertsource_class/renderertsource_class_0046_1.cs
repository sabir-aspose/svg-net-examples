using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Devices;   // concrete IDevice implementations
using Aspose.Svg.Rendering.Options;   // RenderingOptions, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the source to be rendered)
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create a rendering device – here we render to a PNG file.
        //    PngDevice is a concrete IDevice implementation provided by Aspose.SVG.
        using (var device = new PngDevice("output.png"))
        {
            // 3. (Optional) configure rendering options
            var options = new RenderingOptions
            {
                BackgroundColor = System.Drawing.Color.White
            };
            device.Options = options;

            // 4. Create the concrete renderer (SvgRenderer derives from Renderer<SvgDocument>)
            using (var renderer = new SvgRenderer())
            {
                // 5. Render the SVG document onto the device
                renderer.Render(device, svgDoc);
            }
        }

        Console.WriteLine("SVG has been rendered to output.png");
    }
}
