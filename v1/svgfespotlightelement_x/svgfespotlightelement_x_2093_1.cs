using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feSpotLight> element and set its X coordinate.
        var spotLightBuilder = new SVGFESpotLightElementBuilder()
                                   .X(150)               // x‑coordinate of the light source
                                   .Y(80)                // (optional) y‑coordinate
                                   .Z(30)                // (optional) z‑coordinate
                                   .PointsAtX(0)         // where the light points
                                   .PointsAtY(0)
                                   .PointsAtZ(0)
                                   .SpecularExponent(10); // optional extra attribute

        // 3. Create the element inside the document.
        SVGFESpotLightElement spotLight = spotLightBuilder.Build(doc);

        // 4. Read back the X coordinate through the X property.
        double xCoord = spotLight.X.BaseVal;   // SVGAnimatedNumber -> BaseVal gives the numeric value
        Console.WriteLine($"SpotLight X = {xCoord}");
    }
}
