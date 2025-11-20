using System;
using Aspose.Svg;
using Aspose.Svg.Filters;   // contains SVGFEDisplacementMapElement

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <feDisplacementMap> filter.
        //    (Replace "sample.svg" with the path to your file.)
        SVGDocument doc = new SVGDocument("sample.svg");

        // 2. Locate the first <feDisplacementMap> element in the document.
        //    The DOM API of Aspose.SVG provides GetElementsByTagName.
        var feNode = doc.RootElement
                         .GetElementsByTagName("feDisplacementMap")[0] 
                         as SVGFEDisplacementMapElement;

        if (feNode == null)
        {
            Console.WriteLine("No <feDisplacementMap> element found.");
            return;
        }

        // 3. Read the Height property (SVGAnimatedLength).
        SVGAnimatedLength heightAnim = feNode.Height;

        // 4. The actual numeric value is stored in BaseVal (user‑units).
        float heightValue = heightAnim.BaseVal.Value;

        // 5. Output the height.
        Console.WriteLine($"<feDisplacementMap> height = {heightValue}");
    }
}
