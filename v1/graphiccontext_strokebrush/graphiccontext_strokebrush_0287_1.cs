using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // for ImageDevice
// using Aspose.Svg.Drawing;       // needed for concrete brush classes (e.g., SolidBrush)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a rendering device (PNG output) and obtain its GraphicContext
        using (var device = new ImageDevice(new ImageDeviceOptions { Width = 500, Height = 500 }))
        {
            GraphicContext gc = device.GraphicContext;

            // 3. Inspect the current StrokeBrush
            IBrush currentBrush = gc.StrokeBrush;
            Console.WriteLine($"Default StrokeBrush type: {currentBrush?.GetType().Name ?? "null"}");

            // 4. Replace the brush (uncomment when you have a concrete brush implementation)
            // var solidBrush = new SolidBrush(Color.Red);   // SolidBrush implements ISolidBrush : IBrush
            // gc.StrokeBrush = solidBrush;

            // 5. Render the SVG using the (possibly modified) GraphicContext
            device.Render(svgDoc);
            device.Save("output.png");
        }
    }
}
