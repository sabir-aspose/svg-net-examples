using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Create a stream that will receive the XPS output.
        using (var outStream = new FileStream("output.xps", FileMode.Create))
        {
            // 2. Initialise a concrete rendering device (XpsDevice) with the stream.
            var xpsDevice = new XpsDevice(outStream);

            // 3. Obtain the device‑specific rendering options via the Options property.
            var renderingOptions = xpsDevice.Options;   // type is XpsRenderingOptions

            // (Optional) Inspect the options – you can change any supported property here.
            Console.WriteLine($"Device: {xpsDevice.GetType().Name}");
            Console.WriteLine($"Options type: {renderingOptions.GetType().Name}");

            // 4. Load an SVG document and render it to the XPS device.
            var document = new SvgDocument("sample.svg");
            document.Render(xpsDevice);
        }

        Console.WriteLine("SVG has been rendered to output.xps");
    }
}
