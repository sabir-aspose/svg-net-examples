using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (the DOM context)
        var doc = new Document();

        // 2. Build a <line> element with a few attributes
        var lineBuilder = new SVGLineElementBuilder()
            .Attribute("x1", "20")
            .Attribute("y1", "20")
            .Attribute("x2", "180")
            .Attribute("y2", "80")
            .Attribute("stroke", "blue")
            .Attribute("stroke-width", "2");

        // 3. Build the element as a generic SVGElement
        SVGElement line = lineBuilder.BuildElement(doc);

        // 4. Append the element to the root <svg> node
        doc.RootElement.AppendChild(line);

        // 5. Save the SVG file (optional, just to see the result)
        doc.Save("output.svg");
    }
}
