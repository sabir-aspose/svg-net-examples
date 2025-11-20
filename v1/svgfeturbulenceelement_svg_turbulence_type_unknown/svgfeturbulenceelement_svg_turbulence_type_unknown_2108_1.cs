using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGFETurbulenceElement
using Aspose.Svg.Builder;          // contains SVGFETurbulenceElementBuilder

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document that contains an <feTurbulence> filter.
        var doc = new SVGDocument();
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        doc.RootElement.AppendChild(filter);

        // Build the <feTurbulence> element – we use a valid type (turbulence).
        var turbBuilder = new SVGFETurbulenceElementBuilder()
                              .Type(TurbulenceType.Turbulence)   // valid predefined type
                              .BaseFrequency(0.05, null)
                              .NumOctaves(2)
                              .Seed(0);
        // The builder returns the created element; we add it to the filter.
        var turbElement = turbBuilder.Build();
        filter.AppendChild(turbElement);

        // 2. Read the type back and compare with the UNKNOWN constant.
        var typeEnum = turbElement.Type;                 // SVGAnimatedEnumeration
        ushort typeValue = (ushort)typeEnum.BaseVal;    // numeric value of the attribute

        if (typeValue == SVGFETurbulenceElement.SVG_TURBULENCE_TYPE_UNKNOWN)
        {
            Console.WriteLine("The <feTurbulence> type is unknown (invalid SVG).");
        }
        else
        {
            Console.WriteLine($"The <feTurbulence> type is known: {typeValue}");
            // For illustration, show the two valid values:
            Console.WriteLine($"  TURBULENCE   = {SVGFETurbulenceElement.SVG_TURBULENCE_TYPE_TURBULENCE}");
            Console.WriteLine($"  FRACTALNOISE = {SVGFETurbulenceElement.SVG_TURBULENCE_TYPE_FRACTALNOISE}");
        }
    }
}
