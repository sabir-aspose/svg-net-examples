using System;
using Aspose.Svg;                     // SVGDocument
using Aspose.Svg.Rendering;           // IDevice, Device<TGraphicContext,TRenderingOptions>
using Aspose.Svg.Rendering.Image;     // concrete device, e.g. PngDevice (provided by the library)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (or SVG string) into an SVGDocument.
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a rendering device – here we use a PNG device that writes to a file.
        //    (Any IDevice implementation can be used: PDF, JPEG, etc.)
        using (IDevice device = new PngDevice("output.png"))
        {
            // 3. Render the whole document to the device.
            svgDoc.RenderTo(device);
        }

        Console.WriteLine("SVG has been rendered to output.png");
    }
}
