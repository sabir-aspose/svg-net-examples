using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feSpecularLighting primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddFeSpecularLighting(
                new SVGFESpecularLightingElementBuilder()
                    .SurfaceScale(1.0)          // height of the surface
                    .SpecularConstant(1.0)      // specular reflection constant
                    .SpecularExponent(30.0)     // <-- focus of the highlight
                    .Result("specLight"));      // name of the output

        // 3. Append the filter to the document's <defs> section
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 4. Retrieve the created feSpecularLighting element to read its exponent
        var specularElem = doc.GetElementsByTagName("feSpecularLighting")[0] 
                           as SVGFESpecularLightingElement;

        // The SpecularExponent property returns an SVGAnimatedNumber.
        // Its BaseVal holds the actual numeric value.
        double exponent = specularElem.SpecularExponent.BaseVal;
        Console.WriteLine($"SpecularExponent = {exponent}");
    }
}
