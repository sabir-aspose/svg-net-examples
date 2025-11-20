using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document – this supplies the context for the builder.
        Document doc = new Document();

        // 2. Initialise the builder for the root <svg> element.
        var svgBuilder = new SVGSVGElementBuilder()
            .Attribute("width",  "200")          // set width attribute
            .Attribute("height", "100")          // set height attribute
            .BaseProfile(1.2);                    // optional: set baseProfile="1.2"

        // 3. Build the <svg> element and add it to the document.
        SVGSVGElement rootSvg = svgBuilder.Build(doc);

        // 4. (Optional) Add a simple child element – a red rectangle.
        var rectBuilder = new SVGRectElementBuilder()
            .Attribute("x", "10")
            .Attribute("y", "10")
            .Attribute("width", "180")
            .Attribute("height", "80")
            .Attribute("fill", "red");

        // Build the rectangle inside the same document and attach it to the root <svg>.
        rootSvg.AppendChild(rectBuilder.Build(doc));

        // 5. Save the resulting SVG file.
        doc.Save("output.svg");
    }
}
