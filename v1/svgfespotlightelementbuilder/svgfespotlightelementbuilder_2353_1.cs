using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new Document();

        // 2️⃣ Build a <feSpotLight> element with the desired attributes
        var spotLight = new SVGFESpotLightElementBuilder()
            .X(30)                     // light source X
            .Y(20)                     // light source Y
            .Z(50)                     // light source Z
            .PointsAtX(0)              // where the light points (X)
            .PointsAtY(0)              // where the light points (Y)
            .PointsAtZ(0)              // where the light points (Z)
            .LimitingConeAngle(45)     // cone opening angle
            .SpecularExponent(10)      // focus of the specular highlight
            .Build(doc);               // insert into the document

        // 3️⃣ (Optional) Attach the spot‑light to a filter for demonstration
        var filter = new SVGFilterElement(doc);
        filter.Id = "myFilter";
        filter.Children.Add(spotLight);
        doc.RootElement.Children.Add(filter);

        // 4️⃣ Save the SVG (or inspect the generated XML)
        doc.Save("SpotLightExample.svg");
        Console.WriteLine("SVG with <feSpotLight> created.");
    }
}
