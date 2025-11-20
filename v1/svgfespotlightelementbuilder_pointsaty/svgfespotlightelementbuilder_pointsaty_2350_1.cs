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

        // 2. Build a filter that contains an feSpotLight element
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("spotLightFilter")
            .FilterUnits(FilterUnits.ObjectBoundingBox);

        // 3. Configure the feSpotLight source
        var spotLightBuilder = new SVGFESpotLightElementBuilder()
            .X(0)                     // light source position (x)
            .Y(0)                     // light source position (y) – using the same builder method pattern
            .Z(0)                     // light source position (z)
            .PointsAtX(30)            // point the light at (x)
            .PointsAtY(60)            // <-- sets the pointsAtY attribute
            .PointsAtZ(0)             // point the light at (z)
            .SpecularExponent(2)      // how focused the highlight is
            .LimitingConeAngle(45);   // cone angle of the spot light

        // 4. Add the spot‑light to the filter
        filterBuilder.AddChild(spotLightBuilder);

        // 5. Append the filter to the document’s <defs> section
        doc.RootElement.AppendChild(filterBuilder.Build(doc));

        // 6. (Optional) Apply the filter to a simple rectangle so you can see the effect
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#spotLightFilter)")
            .Build(doc);
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("SpotLightExample.svg");
        Console.WriteLine("SVG with feSpotLight saved.");
    }
}
