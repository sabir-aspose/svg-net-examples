using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Build a <g> element and set a few attributes
        SVGGElementBuilder gBuilder = new SVGGElementBuilder()
            .Attribute("transform", "translate(40,40)")
            .Attribute("stroke", "steelblue")
            .Attribute("fill", "none");

        // 3. Build the group element inside the document
        SVGGElement group = gBuilder.Build(doc);

        // 4. Attach the group to the root <svg> element
        doc.RootElement.AppendChild(group);

        // (Optional) Save the result
        doc.Save("grouped.svg");
    }
}
