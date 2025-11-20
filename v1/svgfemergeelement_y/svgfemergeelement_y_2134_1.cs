using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Filters;            // SVGFEMergeElement lives here
using Aspose.Svg.Dom;                // DOM helpers (e.g., GetElementsByTagName)

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a filter with an <feMerge> element
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <feMerge> element inside any <filter>
        var mergeElements = doc.GetElementsByTagName("feMerge");
        if (mergeElements.Length == 0)
        {
            Console.WriteLine("No <feMerge> element found.");
            return;
        }

        // 3. Cast the DOM node to SVGFEMergeElement
        var merge = (SVGFEMergeElement)mergeElements[0];

        // 4. Access the Y attribute (SVGAnimatedLength)
        SVGAnimatedLength yLength = merge.Y;

        // 5. Print the current value.  SVGAnimatedLength inherits ToString()
        //    from its base types, so we can simply call ToString().
        Console.WriteLine($"<feMerge> Y attribute = {yLength}");
    }
}
