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

        // 2. Build an <feSpotLight> element and set the point it looks at
        var spotLightBuilder = new SVGFESpotLightElementBuilder()
                                   .X(30)               // light source X
                                   .Y(40)               // light source Y
                                   .PointsAtX(0)        // target point X
                                   .PointsAtY(0)        // target point Y
                                   .PointsAtZ(100);     // <-- the z‑coordinate we are interested in

        // 3. Build the element (the builder returns SVGFESpotLightElement)
        SVGFESpotLightElement spotLight = spotLightBuilder.Build();

        // 4. Add the spot‑light to a filter (required by SVG, but not the focus here)
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(spotLight);
        doc.RootElement.AppendChild(filter);

        // 5. Read the PointsAtZ value
        SVGAnimatedNumber pointsAtZ = spotLight.PointsAtZ;
        Console.WriteLine($"pointsAtZ = {pointsAtZ.BaseVal}");   // BaseVal holds the numeric value
    }
}
