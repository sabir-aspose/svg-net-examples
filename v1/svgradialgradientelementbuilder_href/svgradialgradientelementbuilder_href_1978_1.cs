using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new Document();

        // 2️⃣ <defs> container for reusable definitions
        var defs = new SVGDefsElementBuilder().Build(doc);
        doc.RootElement.AppendChild(defs);

        // 3️⃣ Base radial gradient (id = "gradBase")
        var baseGrad = new SVGRadialGradientElementBuilder()
            .Attribute("id", "gradBase")          // give it an id
            // (stops would be added here – omitted for brevity)
            .Build(doc);
        defs.AppendChild(baseGrad);

        // 4️⃣ Alias gradient that re‑uses the base gradient
        var aliasGrad = new SVGRadialGradientElementBuilder()
            .Attribute("id", "gradAlias")         // id for the alias
            .Href("#gradBase")                    // ← the important call
            .Build(doc);
        defs.AppendChild(aliasGrad);

        // 5️⃣ Use the alias gradient on a shape
        var circle = new SVGCircleElementBuilder()
            .Attribute("cx", "150")
            .Attribute("cy", "150")
            .Attribute("r",  "100")
            .Attribute("fill", "url(#gradAlias)") // refers to the alias gradient
            .Build(doc);
        doc.RootElement.AppendChild(circle);

        // 6️⃣ Save the SVG
        doc.Save("RadialGradientWithHref.svg");
    }
}
