using System;
using Aspose.Svg.Dom;                     // Document
using Aspose.Svg.Rendering;                // IDevice
using Aspose.Svg.Rendering.Xps;            // XpsDevice

class Program
{
    static void Main()
    {
        // 1. Load or create an SVG document.
        //    (Here we just create an empty Document; normally you would load an SVG file.)
        Document svgDoc = new Document();

        // 2. Create a concrete device – XpsDevice writes the result to an XPS file.
        using (XpsDevice device = new XpsDevice("output.xps"))
        {
            // 3. Start rendering the document.
            device.BeginDocument(svgDoc);

            //   Rendering commands would go here (e.g., device.BeginElement(...), device.AddRect(...))

            // 4. Finish rendering.
            device.EndDocument();
        }

        Console.WriteLine("XPS file 'output.xps' has been created.");
    }
}
