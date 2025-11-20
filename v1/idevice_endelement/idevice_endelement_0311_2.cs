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
        var svgDocument = new SVGDocument("sample.svg");   // any valid SVG file

        // 2. Create a device that will render to an XPS file
        using (var stream = new FileStream("output.xps", FileMode.Create))
        using (var device = new XpsDevice(stream))
        {
            // 3. Start the rendering sequence
            device.BeginDocument();
            device.BeginPage();

            // 4. Render the root element (the SVG element itself)
            Element root = svgDocument.RootElement;   // the <svg> element
            // (normally you would call device.BeginElement(root) here,
            //  but the API fragment we have only shows EndElement.)

            // 5. Finish rendering this element
            device.EndElement(root);   // <-- the method we are demonstrating

            // 6. End page and document
            device.EndPage();
            device.EndDocument();
        }

        Console.WriteLine("Rendering completed – XPS saved to output.xps");
    }
}
