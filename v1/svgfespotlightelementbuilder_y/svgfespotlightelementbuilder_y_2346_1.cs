using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feSpotLight> element.
        var spotLightBuilder = new SVGFESpotLightElementBuilder()
                                   .X(30)          // x‑coordinate of the light source
                                   .Y(80)          // y‑coordinate of the light source  <-- our focus
                                   .Z(50)          // z‑coordinate (depth)
                                   .LimitingConeAngle(30); // optional, limits the cone

        // 3. Create a <feSpecularLighting> filter that uses the spot light.
        var specularBuilder = new SVGFESpecularLightingElementBuilder()
                                  .SpecularExponent(20)   // how sharp the highlight is
                                  .SpecularConstant(1.0); // intensity

        // 4. Add the spot‑light to the specular‑lighting element.
        specularBuilder.SpotLight(spotLightBuilder);

        // 5. Build the filter element and attach it to the document.
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(specularBuilder.Build(doc));
        doc.RootElement.AppendChild(filter);

        // 6. Save the SVG (optional – just to see the result).
        doc.Save("SpotLightExample.svg");
    }
}
