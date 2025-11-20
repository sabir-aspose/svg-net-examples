using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create a device configuration and choose the page‑writing strategy
        var config = new DeviceConfiguration<GraphicContext, RenderingOptions>();
        config.PageWritingStrategy = PageWritingStrategy<GraphicContext, RenderingOptions>.MultipleStreams;

        // 3. Create a rendering device (e.g., PDF) using the configuration
        //    (the concrete device type depends on the target format you need)
        using var output = new MemoryStream();                     // placeholder stream
        var device = new PdfDevice(output, config);                // PdfDevice is a typical device class

        // 4. Render the SVG
        device.Render(svgDoc);

        // 5. The device has now written each page to its own stream.
        //    For demonstration we just show the size of the generated data.
        Console.WriteLine($"Rendered PDF size: {output.Length} bytes");
    }
}
