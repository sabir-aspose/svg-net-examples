using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <marker> element (arrowhead) using the builder.
        var marker = new SVGMarkerElementBuilder()
                         .Id("arrow")
                         .MarkerWidth(10)
                         .MarkerHeight(10)
                         .RefX(5)          // reference point (center)
                         .RefY(5)
                         .Orient(Orient.Auto)   // <-- sets orient to "auto"
                         .Build();

        // 3. Add a simple path that uses the marker.
        var path = new SVGPathElementBuilder()
                       .D("M 20 20 L 180 20")   // horizontal line
                       .Stroke("black")
                       .StrokeWidth(2)
                       .MarkerEnd("url(#arrow)") // attach the marker
                       .Build();

        // 4. Insert the elements into the document.
        doc.Root.AppendChild(marker);
        doc.Root.AppendChild(path);

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("marker_auto.svg");
    }
}
