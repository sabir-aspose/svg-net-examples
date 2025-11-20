using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter with an <feMorphology> primitive
        var document = new SVGDocument("input.svg");

        // Find the first <feMorphology> element in the document
        var morphology = document.GetElementsByTagName("feMorphology")[0] as SVGFEMorphologyElement;
        if (morphology == null)
        {
            Console.WriteLine("<feMorphology> element not found.");
            return;
        }

        // The Width property belongs to the filter that owns this primitive
        SVGAnimatedLength widthAnim = morphology.Width;

        // Read the base (static) value of the width attribute
        // (BaseVal is the underlying SVGLength; its Value property holds the numeric part)
        double widthValue = widthAnim.BaseVal.Value;
        UnitType widthUnit = widthAnim.BaseVal.UnitType;

        Console.WriteLine($"Filter width = {widthValue}{widthUnit}");
    }
}
