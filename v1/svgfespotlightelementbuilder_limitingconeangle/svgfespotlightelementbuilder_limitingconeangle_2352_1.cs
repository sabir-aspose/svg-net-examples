using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2️⃣ Add a <defs> section that will hold the filter.
        var defs = (SVGDefsElement)svgDoc.CreateElement("defs");
        svgDoc.RootElement.AppendChild(defs);

        // 3️⃣ Create a filter element (id = "myFilter").
        var filter = (SVGFilterElement)svgDoc.CreateElement("filter");
        filter.Id = "myFilter";
        defs.AppendChild(filter);

        // 4️⃣ Build an <feSpotLight> element and set its limiting cone angle.
        //    The builder only needs the LimitingConeAngle call for this demo.
        var spotLightBuilder = new SVGFESpotLightElementBuilder()
                                   .LimitingConeAngle(30.0);   // 30° cone

        // 5️⃣ Attach the built spot‑light to a <feSpecularLighting> primitive.
        //    (AddFeSpecularLighting is part of the Aspose.SVG builder extensions.)
        filter.AddFeSpecularLighting(sb =>
        {
            sb.SpecularExponent(20)          // optional – just to show chaining
              .LightSource(spotLightBuilder); // inject the spot‑light we configured
        });

        // 6️⃣ Save the SVG (optional – just to see the result).
        svgDoc.Save("SpotLightExample.svg");
    }
}
