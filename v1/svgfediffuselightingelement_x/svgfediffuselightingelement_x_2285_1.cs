using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document.
        var doc = new SVGDocument();

        // 2️⃣ Build a <feDiffuseLighting> element.
        var diffuse = new SVGFEDiffuseLightingElementBuilder()
            .DiffuseConstant(1.2)   // stronger diffuse effect
            .SurfaceScale(2.0)      // higher surface for lighting
            .Attribute("in", "SourceGraphic"); // use the original graphic as input

        // 3️⃣ Assemble a <filter> that contains the diffuse lighting primitive.
        var filter = new SVGFilterElementBuilder()
            .AddChild(diffuse)          // add the <feDiffuseLighting> we just built
            .Attribute("id", "dlFilter")
            .Build(doc);

        // 4️⃣ Append the filter to the <defs> section.
        doc.RootElement.AppendChild(filter);

        // 5️⃣ Create a shape (a rectangle) and apply the filter.
        var rect = new SVGRectElementBuilder()
            .Attribute("x", "10")
            .Attribute("y", "10")
            .Attribute("width", "180")
            .Attribute("height", "100")
            .Attribute("fill", "orange")
            .Attribute("filter", "url(#dlFilter)")
            .Build(doc);

        doc.RootElement.AppendChild(rect);

        // 6️⃣ Save the SVG.
        doc.Save("DiffuseLighting.svg");
    }
}
