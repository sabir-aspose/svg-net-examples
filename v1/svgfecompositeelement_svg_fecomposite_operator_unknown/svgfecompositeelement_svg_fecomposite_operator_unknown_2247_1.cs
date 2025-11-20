using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace with your own path)
        var doc = new SVGDocument("input.svg");

        // 2. Locate the first <feComposite> element in the document
        //    (the filter primitives are stored as child nodes of <filter>)
        var feComposite = doc.GetElementsByTagName("feComposite")[0] as SVGFECompositeElement;
        if (feComposite == null)
        {
            Console.WriteLine("<feComposite> element not found.");
            return;
        }

        // 3. Read the animated enumeration that represents the 'operator' attribute
        //    The BaseVal property holds the actual numeric value (ushort)
        ushort opValue = feComposite.Operator.BaseVal;

        // 4. Compare with the known constants
        switch (opValue)
        {
            case SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_OVER:
                Console.WriteLine("Operator = over");
                break;
            case SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_IN:
                Console.WriteLine("Operator = in");
                break;
            case SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_OUT:
                Console.WriteLine("Operator = out");
                break;
            case SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_ATOP:
                Console.WriteLine("Operator = atop");
                break;
            case SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_XOR:
                Console.WriteLine("Operator = xor");
                break;
            case SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_ARITHMETIC:
                Console.WriteLine("Operator = arithmetic");
                break;
            case SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_UNKNOWN:
                Console.WriteLine("Operator is unknown / unsupported.");
                break;
            default:
                Console.WriteLine($"Operator has an unexpected value: {opValue}");
                break;
        }
    }
}
