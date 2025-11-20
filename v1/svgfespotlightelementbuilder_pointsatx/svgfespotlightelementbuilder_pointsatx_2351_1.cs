using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <filter> element that will contain the lighting primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("spotLightFilter");               // give the filter an id

        // 3. Build the <feSpotLight> element
        var spotLightBuilder = new SVGFESpotLightElementBuilder()
            .X(0)                 // position of the light source (x)
            .Y(0)                 // position of the light source (y)
            .Z(200)               // position of the light source (z)
            .PointsAtX(100)       // ← the attribute we are interested in
            .PointsAtY(100)       // where the light is aimed (y)
            .PointsAtZ(0)         // where the light is aimed (z)
            .SpecularExponent(2); // optional – controls the highlight size

        // 4. Add the <feSpotLight> to a lighting primitive, e.g. <feDiffuseLighting>
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
            .In("SourceGraphic")
            .SurfaceScale(1)
            .DiffuseConstant(1)
            .AddChild(spotLightBuilder);   // attach the spot‑light

        // 5. Assemble the filter: <filter> → <feDiffuseLighting> → <feSpotLight>
        filterBuilder.AddChild(diffuseBuilder);

        // 6. Append the filter to the <defs> section of the document
        var defs = doc.RootElement.GetOrCreateDefs();
        defs.AppendChild(filterBuilder.Build(doc));

        // 7. Apply the filter to a simple rectangle so we can see the effect
        var rectBuilder = new SVGRectElementBuilder()
            .X(20).Y(20).Width(200).Height(150)
            .Fill("orange")
            .Filter("url(#spotLightFilter)");

        doc.RootElement.AppendChild(rectBuilder.Build(doc));

        // 8. Save the SVG
        doc.Save("SpotLightExample.svg");
        Console.WriteLine("SVG with feSpotLight saved.");
    }
}
