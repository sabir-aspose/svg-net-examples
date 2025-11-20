using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter definition.
        var doc = new SVGDocument("filter-example.svg");

        // Find the first filter primitive element (for example <feBlend>).
        // All filter primitive elements implement ISVGFilterPrimitiveStandardAttributes.
        var feBlend = doc.GetElementsByTagName("feBlend")[0] as ISVGFilterPrimitiveStandardAttributes;

        if (feBlend != null)
        {
            // Access the Y attribute – it is an SVGAnimatedLength.
            SVGAnimatedLength yAttr = feBlend.Y;

            // The animated length exposes its base value (the static part of the animation).
            // Here we simply write the raw value to the console.
            Console.WriteLine($"Filter primitive Y attribute: {yAttr.BaseVal.Value}{yAttr.BaseVal.UnitType}");
        }
        else
        {
            Console.WriteLine("No filter primitive element found.");
        }
    }
}
