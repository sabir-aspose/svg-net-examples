using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <line> element.
        var lineBuilder = new SVGLineElementBuilder();

        // 3. Set the line’s geometry and style via the Attributes collection.
        //    (Attributes is a NamedNodeMap – you can assign string values directly.)
        lineBuilder.Build()
            .Attributes["x1"] = "30";
        lineBuilder.Build()
            .Attributes["y1"] = "30";
        lineBuilder.Build()
            .Attributes["x2"] = "200";
        lineBuilder.Build()
            .Attributes["y2"] = "150";
        lineBuilder.Build()
            .Attributes["stroke"] = "red";
        lineBuilder.Build()
            .Attributes["stroke-width"] = "2";

        // 4. Retrieve the constructed SVGLineElement.
        SVGLineElement line = (SVGLineElement)lineBuilder.Build();

        // 5. Append the line to the document’s root element.
        doc.RootElement.AppendChild(line);

        // 6. Save the SVG file.
        doc.Save("SimpleLine.svg");
    }
}
