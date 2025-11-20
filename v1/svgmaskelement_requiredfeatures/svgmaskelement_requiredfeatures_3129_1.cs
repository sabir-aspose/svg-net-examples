using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // for SVGDocument, SVGMaskElement
using Aspose.Svg.Dom.Svg;      // for SVGStringList

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <mask> element
        var doc = new SVGDocument("sample.svg");

        // Find the first <mask> element in the document
        var mask = doc.GetElementsByTagName("mask")[0] as SVGMaskElement;
        if (mask == null)
        {
            Console.WriteLine("No <mask> element found.");
            return;
        }

        // Access the RequiredFeatures property (read‑only)
        SVGStringList features = mask.RequiredFeatures;

        // Output the collected feature URIs
        if (features.Count == 0)
        {
            Console.WriteLine("<mask> has no requiredFeatures.");
        }
        else
        {
            Console.WriteLine("<mask> requires the following features:");
            foreach (string f in features)
                Console.WriteLine($"  - {f}");
        }
    }
}
