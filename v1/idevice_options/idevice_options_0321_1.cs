using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgPath = "sample.svg";
        var document = new Document(svgPath);

        // 2. Create an XpsDevice that will write to a file
        using (var device = new XpsDevice("output.xps"))
        {
            // 3. Access the rendering options through IDevice.Options
            RenderingOptions opts = device.Options;

            // (Optional) Inspect or modify options here.
            // For demonstration we just write the type name.
            Console.WriteLine($"Rendering options type: {opts.GetType().Name}");

            // 4. Begin a new page (size taken from the SVG by default)
            device.BeginPage(document.Width, document.Height);

            // 5. Render the whole document
            device.BeginDocument(document);
            device.EndDocument();

            // 6. Finish the page
            device.EndPage();
        }

        Console.WriteLine("XPS file created: output.xps");
    }
}
