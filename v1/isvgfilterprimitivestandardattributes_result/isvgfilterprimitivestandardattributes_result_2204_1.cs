using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains ISVGFilterPrimitiveStandardAttributes
using Aspose.Svg.Dom;               // Document, SVGElement, etc.

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a filter with a <feBlend> primitive.
        var doc = new Document(@"filter-example.svg");

        // 2. Find the <feBlend> element (any filter primitive works).
        //    Here we simply take the first element that implements the interface.
        var blendElement = doc.RootElement
                              .GetElementsByTagName("feBlend")[0] as SVGElement;

        // 3. Cast the element to the interface that exposes the common filter attributes.
        var primitive = blendElement as ISVGFilterPrimitiveStandardAttributes;
        if (primitive == null)
        {
            Console.WriteLine("Element does not implement ISVGFilterPrimitiveStandardAttributes.");
            return;
        }

        // 4. Read the animated string that holds the 'result' attribute.
        //    The property returns an SVGAnimatedString; its string representation
        //    contains the current (base) value of the attribute.
        SVGAnimatedString resultAttr = primitive.Result;

        // 5. Output the name that the filter primitive writes to.
        Console.WriteLine($"<feBlend> result attribute = \"{resultAttr}\"");
    }
}
