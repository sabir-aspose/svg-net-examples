using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <filter> with an <feMorphology> primitive
        var doc = new SVGDocument("input.svg");

        // Find the first <feMorphology> element (for demo purposes we assume it exists)
        var morph = doc.RootElement
                       .GetElementsByTagName("feMorphology")[0] as SVGFEMorphologyElement;

        // The Operator property returns an SVGAnimatedEnumeration.
        // Its BaseVal holds the numeric value of the operator attribute.
        ushort opValue = morph.Operator.BaseVal;

        // Compare with the predefined constants
        if (opValue == SVGFEMorphologyElement.SVG_MORPHOLOGY_OPERATOR_DILATE)
        {
            Console.WriteLine("Operator is 'dilate'.");
        }
        else if (opValue == SVGFEMorphologyElement.SVG_MORPHOLOGY_OPERATOR_ERODE)
        {
            Console.WriteLine("Operator is 'erode'.");
        }
        else if (opValue == SVGFEMorphologyElement.SVG_MORPHOLOGY_OPERATOR_UNKNOWN)
        {
            Console.WriteLine("Operator value is unknown / unsupported.");
        }
        else
        {
            Console.WriteLine($"Operator has an unexpected numeric value: {opValue}");
        }
    }
}
