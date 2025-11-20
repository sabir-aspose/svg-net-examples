using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <foreignObject> that will hold a small HTML snippet
        var foreignBuilder = new SVGForeignObjectElementBuilder()
            .Attribute("x", "20")          // left‑top corner
            .Attribute("y", "30")
            .Attribute("width", "200")
            .Attribute("height", "100")
            .TextContent("<div style='font-family:Arial;color:red;'>Hello Aspose SVG!</div>");

        // 3. Add the built element to the document’s root <svg>
        doc.RootElement.AppendChild(foreignBuilder.Build(doc));

        // 4. Save the result (optional)
        doc.Save("foreignObject_example.svg");
    }
}
