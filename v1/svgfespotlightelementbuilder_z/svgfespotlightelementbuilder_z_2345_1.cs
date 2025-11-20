using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a filter that will contain the lighting effect
        var filter = new SVGFilterElement(doc);
        filter.Id = "spotLightFilter";
        doc.RootElement.AppendChild(filter);

        // 3. Build the feSpotLight element
        var spotLight = new SVGFESpotLightElementBuilder()
                            .X(30)                // x‑coordinate of the light source
                            .Y(40)                // y‑coordinate of the light source
                            .Z(50)                // <-- sets the z‑coordinate
                            .PointsAtX(0)         // where the light points (optional)
                            .PointsAtY(0)
                            .PointsAtZ(0)
                            .SpecularExponent(1) // optional attribute
                            .Build(doc);          // creates the element in the document

        // 4. Add the spot light to a diffuse‑lighting primitive
        var diffuse = new SVGFEDiffuseLightingElementBuilder()
                          .DiffuseConstant(1.0)
                          .BuildElement(doc);
        diffuse.AppendChild(spotLight);
        filter.AppendChild(diffuse);

        // 5. Save the SVG (optional – just to see the result)
        doc.Save("SpotLightExample.svg");
    }
}
