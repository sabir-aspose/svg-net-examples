using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Add a filter definition
        var filter = new SVGFilterElement(doc);
        filter.Id = "spotFilter";
        doc.RootElement.AppendChild(filter);

        // 3. Add a diffuse‑lighting primitive to the filter
        var diffuse = new SVGFEDiffuseLightingElementBuilder()
            .DiffuseConstant(1.0)          // optional – set lighting strength
            .BuildElement(doc);            // creates the <feDiffuseLighting> element
        filter.AppendChild(diffuse);

        // 4. Build the <feSpotLight> element and attach it to the diffuse lighting
        var spotLight = new SVGFESpotLightElementBuilder()
            .X(30)                         // x‑coordinate of the light source
            .Y(30)                         // y‑coordinate of the light source
            .PointsAtZ(0)                  // point the light toward Z = 0
            .LimitingConeAngle(45)         // cone width in degrees
            .SpecularExponent(2)           // focus of the specular highlight
            .BuildElement(doc);            // creates the <feSpotLight> element

        diffuse.AppendChild(spotLight);

        // 5. Use the filter on a simple rectangle
        var rect = new SVGRectElement(doc)
        {
            X = 10, Y = 10, Width = 180, Height = 180,
            Fill = new SVGPaint("red"),
            Filter = new SVGPaint("url(#spotFilter)")
        };
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("SpotLightExample.svg");
    }
}
