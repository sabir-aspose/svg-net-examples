using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Rendering.Xps;   // concrete Device implementation

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgPath = "sample.svg";
        Document svgDoc = new Document(svgPath);

        // 2. Create a concrete rendering device – XpsDevice writes an XPS file
        using (var device = new XpsDevice("output.xps"))
        {
            // 3. Render the SVG onto the device
            svgDoc.RenderTo(device);
        }

        Console.WriteLine("SVG has been rendered to output.xps");
    }
}
