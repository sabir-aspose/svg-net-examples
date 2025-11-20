using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feSpecularLighting element.
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("specularFilter")
            // Set kernelUnitLength: X = 2, Y = 3
            .SpecularLighting()
                .KernelUnitLength(2.0, 3.0)   // <-- sets both X and Y
                .SpecularConstant(1.0)       // required attribute
                .SpecularExponent(20.0)      // required attribute
                .SurfaceScale(1.0)           // required attribute
                .LightSource(new SVGPointLightElementBuilder()
                                 .X(0).Y(0).Z(10)); // simple point light

        // 3. Append the filter to the document's <defs>.
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 4. Retrieve the created feSpecularLighting element.
        var specularElem = doc
            .GetElementsByTagName("feSpecularLighting")[0] as SVGFESpecularLightingElement;

        // 5. Read the Y component of kernelUnitLength.
        SVGAnimatedNumber kernelY = specularElem.KernelUnitLengthY;
        Console.WriteLine($"kernelUnitLength Y = {kernelY.BaseVal}");

        // (Optional) Save the SVG to verify the filter.
        doc.Save("specular.svg");
    }
}
