using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgPath = "sample.svg";
        var document = new SVGDocument(svgPath);

        // 2. Prepare an ImageDevice (PNG output)
        using var output = new FileStream("output.png", FileMode.Create);
        var device = new ImageDevice(output, new ImageDeviceOptions { Width = 800, Height = 600 });

        // 3. Render the SVG
        device.Render(document);

        // 4. Inspect the element that was last processed
        Element lastElement = device.GraphicContext.CurrentElement;
        Console.WriteLine($"Last processed element: {lastElement?.TagName ?? "none"}");
    }
}
