using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter that contains a feSpotLight.
        var filter = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddChild(
                new SVGFESpotLightElementBuilder()
                    .X(200)                     // light position X
                    .Y(150)                     // light position Y
                    .Z(100)                     // light position Z
                    .PointsAtX(200)             // where the light points
                    .PointsAtY(150)
                    .PointsAtZ(0)
                    .LimitingConeAngle(30)      // ← set the cone angle (degrees)
                    .SpecularExponent(1)        // required for feSpotLight
                    .Build())
            .Build();

        // 3. Append the filter to the <defs> section.
        doc.RootElement.AppendChild(filter);

        // 4. (Optional) Read back the limiting cone angle from the created element.
        var spotLight = (SVGFESpotLightElement)filter.FirstChild;
        double angle = spotLight.LimitingConeAngle.BaseVal;   // 30
        System.Console.WriteLine($"Limiting cone angle = {angle}°");

        // 5. Save the SVG (or render it later).
        doc.Save("spotlight.svg");
    }
}
