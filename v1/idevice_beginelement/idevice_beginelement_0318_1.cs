using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgPath = "sample.svg";                 // <-- your SVG file
        Document svgDoc = new Document(svgPath);

        // 2. Create an XPS device that writes to a file
        using (var xpsDevice = new XpsDevice("output.xps"))
        {
            // 3. Start rendering the document
            xpsDevice.BeginDocument(svgDoc);

            // 4. Begin rendering the root element (<svg>)
            Element root = svgDoc.RootElement;      // the top‑level element
            xpsDevice.BeginElement(root);

            // (Optional) you could render child elements here manually

            // 5. Finish the element and the page
            xpsDevice.EndElement(root);
            xpsDevice.EndPage();
        }

        Console.WriteLine("XPS file created: output.xps");
    }
}
