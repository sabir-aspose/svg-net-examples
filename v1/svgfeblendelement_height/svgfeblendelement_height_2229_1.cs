using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an <feBlend> filter.
        // (Replace the path with your own SVG file.)
        var doc = new SVGDocument("filter-example.svg");

        // Find the first <feBlend> element in the document.
        // The query returns an SVGFEBlendElement instance.
        var blend = doc.RootElement
                       .GetElementsByTagName("feBlend")[0] as SVGFEBlendElement;

        if (blend != null)
        {
            // Read the Height property – it is an SVGAnimatedLength.
            SVGAnimatedLength heightAnim = blend.Height;

            // The actual numeric value is stored in the BaseVal property
            // (the Length object).  We can output its value and its unit.
            Console.WriteLine($"<feBlend> height = {heightAnim.BaseVal.Value} {heightAnim.BaseVal.UnitType}");
        }
        else
        {
            Console.WriteLine("No <feBlend> element found in the SVG.");
        }
    }
}
