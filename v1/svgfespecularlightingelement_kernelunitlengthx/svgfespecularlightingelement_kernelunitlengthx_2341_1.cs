using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter with feSpecularLighting
        var filter = new SVGFilterElement(doc);
        filter.Id = "specularFilter";

        var specular = new SVGFESpecularLightingElementBuilder(doc)
                            .In("SourceGraphic")          // input source
                            .SpecularConstant(1.0)        // optional, default 1
                            .SpecularExponent(20)         // optional, default 1
                            .KernelUnitLength(2.0, 1.0)   // X = 2, Y = 1
                            .Build();                     // returns SVGFESpecularLightingElement

        // 3. Append the primitive to the filter and the filter to the SVG root
        filter.AppendChild(specular);
        doc.RootElement.AppendChild(filter);

        // 4. Read back the X component of kernelUnitLength
        SVGAnimatedNumber kernelX = specular.KernelUnitLengthX;
        Console.WriteLine($"kernelUnitLengthX = {kernelX.BaseVal}"); // prints 2

        // (Optional) Save the SVG to verify the markup
        // doc.Save("output.svg");
    }
}
