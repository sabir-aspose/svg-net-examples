using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <line> element
        var lineBuilder = new SVGLineElementBuilder()
        {
            // line coordinates (as strings – the builder stores them as attribute values)
            X1 = "20",
            Y1 = "30",
            X2 = "180",
            Y2 = "150",

            // optional shape/paint attributes
            Stroke = "blue",
            StrokeWidth = "2"
        };

        // 3. Convert the builder into a concrete SVGLineElement
        SVGLineElement line = lineBuilder.Build();

        // 4. Append the line to the root <svg> element
        doc.Root.AppendChild(line);

        // 5. Save the SVG file (or stream)
        doc.Save("line_example.svg");
    }
}
