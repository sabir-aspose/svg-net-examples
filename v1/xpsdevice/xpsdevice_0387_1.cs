using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Load the SVG file
        var svgPath = "sample.svg";
        var document = new SvgDocument(svgPath);

        // 2. Create an XpsDevice – you can pass a file name, a Stream, or a
        //    ICreateStreamProvider. Here we use a file name.
        using (var xpsDevice = new XpsDevice("output.xps"))
        {
            // 3. Render the SVG to the XpsDevice.
            //    (The actual rendering call is part of the Aspose.SVG rendering API;
            //     the device instance is supplied to that API.)
            document.RenderToDevice(xpsDevice);
        }

        Console.WriteLine("XPS file created: output.xps");
    }
}
