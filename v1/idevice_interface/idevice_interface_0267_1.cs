using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document.
        var svgPath = "sample.svg";
        Document svgDoc = new Document(svgPath);

        // 2. Create an XpsDevice – this is an IDevice implementation.
        //    The constructor that takes a file name creates the output XPS file.
        using (IDevice device = new XpsDevice("output.xps"))
        {
            // 3. Render the SVG document onto the device.
            var renderer = new Renderer<Document>();
            renderer.Render(device, svgDoc);
        }

        Console.WriteLine("SVG has been rendered to output.xps");
    }
}
