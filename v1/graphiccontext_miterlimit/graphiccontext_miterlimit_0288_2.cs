using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // ImageDevice derives from GraphicContext

class Program
{
    static void Main()
    {
        // 1. Load an SVG that has a path with a sharp angle.
        var svgDoc = new SvgDocument("sharp-angle.svg");

        // 2. Create an ImageDevice – it owns an ImageGraphicContext (derived from GraphicContext).
        using var device = new ImageDevice("output.png");

        // 3. Set the miter‑limit on the device’s graphic context.
        device.GraphicContext.MiterLimit = 2.0f;   // default is 10; lower values trim long spikes

        // 4. Render the SVG using the configured context.
        device.Render(svgDoc);

        Console.WriteLine($"MiterLimit applied: {device.GraphicContext.MiterLimit}");
    }
}
