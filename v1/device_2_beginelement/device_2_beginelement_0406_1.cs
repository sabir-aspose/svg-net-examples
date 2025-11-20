using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;   // XpsDevice derives from Device<TGraphicContext,TRenderingOptions>

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create a rendering device (XPS in this case)
        using (var device = new XpsDevice("output.xps"))
        {
            // 3. Begin rendering the whole document
            device.BeginDocument(svgDoc);

            // 4. Render a specific element (e.g., the first <rect> in the SVG)
            Element element = svgDoc.RootElement.FirstElementChild; // just an example
            if (element != null)
            {
                // Start rendering this node
                device.BeginElement(element);

                // ... any custom drawing could be inserted here ...

                // Finish rendering this node
                device.EndElement(element);
            }

            // 5. Finish the document
            device.EndDocument();
        }

        Console.WriteLine("Rendering completed – output.xps created.");
    }
}
