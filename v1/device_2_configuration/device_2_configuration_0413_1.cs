using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;
using Aspose.Svg.Rendering.Xps.Options;   // for XpsRenderingOptions
using Aspose.Svg.Rendering.Xps.Strategies; // for PageWritingStrategy (if needed)

class MyXpsDevice : XpsDevice
{
    // expose the protected Configuration property
    public DeviceConfiguration<XpsGraphicContext, XpsRenderingOptions> Config => base.Configuration;

    public MyXpsDevice(string outputPath) : base(outputPath) { }
}

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any source works)
        var svg = new SVGDocument(@"sample.svg");

        // 2. Create the custom XPS device
        var device = new MyXpsDevice("output.xps");

        // 3. (optional) Change a configuration setting – e.g., page‑writing strategy
        //    (the concrete strategy type depends on the library version;
        //     here we just illustrate the assignment)
        // device.Config.PageWritingStrategy = new SinglePageStrategy<XpsGraphicContext, XpsRenderingOptions>();

        // 4. Render the SVG to XPS
        device.Render(svg);

        Console.WriteLine("SVG rendered to XPS successfully.");
    }
}
