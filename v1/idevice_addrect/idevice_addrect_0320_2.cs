using System;
using System.Drawing;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Load an SVG (any valid SVG file – here we just need a document object)
        var svgDoc = new SVGDocument("input.svg");

        // 2. Create a device that will render to an XPS file
        using var outStream = new FileStream("output.xps", FileMode.Create);
        IDevice device = new XpsDevice(outStream);

        // 3. Begin the rendering session
        device.BeginDocument();

        // 4. Append a rectangle (10,20) with width=200 and height=100 to the current path
        device.AddRect(new RectangleF(10, 20, 200, 100));

        // 5. End the rendering session – the rectangle will be drawn in the output XPS
        device.EndDocument();

        Console.WriteLine("XPS file with rectangle created: output.xps");
    }
}
