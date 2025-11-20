using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // for SVGDocument, SVGGraphicsElement
using Aspose.Svg.Dom.Svg;      // for specific element types

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // 2. Get the root <svg> element – it derives from SVGGraphicsElement
        SVGGraphicsElement root = doc.RootElement as SVGGraphicsElement;

        // 3. Read the RequiredExtensions list
        SVGStringList reqExt = root.RequiredExtensions;

        // 4. Output the extensions (if any)
        if (reqExt.Count > 0)
        {
            Console.WriteLine("requiredExtensions for <svg>:");
            foreach (var ext in reqExt)
                Console.WriteLine("  " + ext);
        }
        else
        {
            Console.WriteLine("<svg> does not specify requiredExtensions.");
        }
    }
}
