using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feSpotLight primitive
        var filter = new SVGFilterElementBuilder()
                         .Id("spotFilter")
                         .Width(200).Height(200)
                         .X(0).Y(0)
                         .Build();

        // 3. Build the feSpotLight element and set where it points
        var spotLight = new SVGFESpotLightElementBuilder()
                            .X(50)               // light source position (x)
                            .Y(50)               // light source position (y)
                            .Z(30)               // light source position (z)
                            .PointsAtX(150)      // point the light toward x = 150
                            .PointsAtY(100)      // point the light toward y = 100
                            .PointsAtZ(0)        // point the light toward z = 0
                            .SpecularExponent(20)
                            .Build();

        // 4. Add the spot‑light to the filter
        filter.AppendChild(spotLight);
        doc.RootElement.AppendChild(filter);

        // 5. Apply the filter to a simple rectangle
        var rect = new SVGRectElementBuilder()
                       .X(20).Y(20).Width(160).Height(160)
                       .Fill("orange")
                       .Filter("url(#spotFilter)")
                       .Build();
        doc.RootElement.AppendChild(rect);

        // 6. Read back the PointsAtX value (animated number)
        SVGAnimatedNumber pointsAtX = spotLight.PointsAtX;
        Console.WriteLine($"pointsAtX = {pointsAtX.BaseVal}");

        // 7. Save the SVG (optional)
        doc.Save("SpotLightExample.svg");
    }
}
