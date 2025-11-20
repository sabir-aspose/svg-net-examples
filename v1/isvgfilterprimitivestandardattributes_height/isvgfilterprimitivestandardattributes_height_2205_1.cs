using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains ISVGFilterPrimitiveStandardAttributes
using Aspose.Svg.Dom;              // for SVGDocument

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter element with id="myFilter"
        var doc = new SvgDocument("input.svg");

        // Find the filter element (any element that implements the interface)
        var filterElement = doc.GetElementById("myFilter") as ISVGFilterPrimitiveStandardAttributes;

        if (filterElement != null)
        {
            // Read the 'height' attribute
            SVGAnimatedLength height = filterElement.Height;

            // The SVGAnimatedLength can be inspected directly or via its string representation
            Console.WriteLine($"Filter height attribute = {height}");
        }
        else
        {
            Console.WriteLine("Filter element not found or does not implement ISVGFilterPrimitiveStandardAttributes.");
        }
    }
}
