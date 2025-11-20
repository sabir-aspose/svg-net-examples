using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new Document();

        // Add a <filter> element to the root
        var filter = new SVGFilterElement(doc);
        doc.RootElement.AppendChild(filter);

        // Add a <feSpecularLighting> primitive that uses a spot‑light source
        filter.AddFeSpecularLighting(
            spot => spot
                .X(120)                     // ← x‑coordinate of the light source
                .PointsAtZ(0)               // point the light is aimed at (z‑coordinate)
                .SpecularExponent(30)       // focus of the specular highlight
                .LimitingConeAngle(45)      // optional – cone angle of the spotlight
        );

        // Save the SVG (the file will contain the filter definition)
        doc.Save("SpotLightExample.svg");
    }
}
