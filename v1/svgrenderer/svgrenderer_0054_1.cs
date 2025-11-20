using System;
using Aspose.Svg;                 // SVGDocument, etc.
using Aspose.Svg.Rendering;      // SvgRenderer, IDevice, ImageDevice, ImageDeviceOptions

class Program
{
    static void Main()
    {
        // 1. Load the SVG file into an SVGDocument.
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create the renderer (it implements IDisposable).
        using var renderer = new SvgRenderer();

        // 3. Create a concrete IDevice – here we use ImageDevice to produce a PNG.
        //    Adjust the options (size, format) as needed.
        using IDevice device = new ImageDevice(
            "output.png",
            new ImageDeviceOptions { Width = 800, Height = 600 });

        // 4. Render the SVG onto the device.
        renderer.Render(device, svgDoc);

        Console.WriteLine("SVG rendered to output.png");
    }
}
