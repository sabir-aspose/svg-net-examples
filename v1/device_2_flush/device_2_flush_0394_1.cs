using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load the source SVG document
        var svgDoc = new SvgDocument(@"input.svg");

        // 2. Prepare an output stream where the rendered result will be written
        using var outStream = new FileStream("output.svg", FileMode.Create, FileAccess.Write);

        // 3. Create a rendering device (generic Device) that writes to the stream
        //    The concrete graphic‑context and rendering‑options types are provided by Aspose.SVG.
        using var device = new Device<SvgGraphicsContext, SvgRenderingOptions>(outStream);

        // 4. Render the SVG document onto the device
        var renderer = new Renderer<SvgDocument>();
        renderer.Render(device, svgDoc);

        // 5. Flush all buffered data to the output file
        device.Flush();          // <-- guarantees the file is complete

        Console.WriteLine("Rendering finished – output saved to output.svg");
    }
}
