using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var svgPath = "sample.svg";
        var document = new Document(svgPath);

        // 2. Create an XPS rendering device that writes to a file.
        using (var xpsDevice = new XpsDevice("output.xps"))
        {
            // 3. Render the SVG document to the XPS device.
            // (If a BeginDocument method existed, it would be called here before rendering.)
            document.Render(xpsDevice);
        }

        Console.WriteLine("SVG has been rendered to output.xps");
    }
}
