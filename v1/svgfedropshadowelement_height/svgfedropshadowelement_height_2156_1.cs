using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter with <feDropShadow>
        var doc = new SVGDocument("input.svg");

        // Find the first <feDropShadow> element in the document
        var dropShadow = doc.RootElement
                           .GetElementsByTagName("feDropShadow")[0] as SVGFEDropShadowElement;

        if (dropShadow == null)
        {
            Console.WriteLine("<feDropShadow> not found.");
            return;
        }

        // Read the Height attribute (SVGAnimatedLength)
        SVGAnimatedLength heightAnim = dropShadow.Height;

        // The base (static) value of the length
        var baseLength = heightAnim.BaseVal;

        // Output the numeric value and its unit type
        Console.WriteLine($"feDropShadow height = {baseLength.Value} {baseLength.UnitType}");
    }
}
