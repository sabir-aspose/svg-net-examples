using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load the source SVG.
        var svgDoc = new SvgDocument("input.svg");

        // 2. Prepare an output stream (e.g., PNG file).
        using var outStream = new FileStream("output.png", FileMode.Create, FileAccess.Write);

        // 3. Create a concrete IDevice that writes to the stream.
        //    Aspose.SVG provides implementations such as SvgDevice, PngDevice, etc.
        //    Replace 'YourDeviceImplementation' with the actual class you use.
        IDevice device = new PngDevice(outStream);   // <-- concrete device

        // 4. Render the SVG onto the device.
        var renderer = new Renderer<SvgDocument>();
        renderer.Render(device, svgDoc);

        // 5. Flush any buffered data to the file.
        device.Flush();

        Console.WriteLine("Rendering completed – output saved to output.png");
    }
}
