using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <marker> element.
        var markerBuilder = new SVGMarkerElementBuilder(doc)
            // Set the viewport size of the marker (10 px wide, 6 px high)
            .MarkerWidth(10, LengthType.Px)
            .MarkerHeight(6, LengthType.Px)
            // Use user‑space coordinates for the marker size
            .MarkerUnits(MarkerUnits.UserSpaceOnUse);

        // 3. Add a simple path that will be used as the marker graphic.
        markerBuilder.Path()
                     .MoveTo(0, 0)
                     .LineTo(10, 3)
                     .LineTo(0, 6)
                     .ClosePath()
                     .Fill("black");

        // 4. Insert the marker into the document’s <defs> section.
        doc.RootElement.Defs.AppendChild(markerBuilder.Build());

        // 5. Create a line that uses the marker as an end arrow.
        var line = new SVGLineElement(doc);
        line.X1 = 20; line.Y1 = 20;
        line.X2 = 180; line.Y2 = 20;
        line.Stroke = "black";
        line.StrokeWidth = 2;
        line.MarkerEnd = "url(#" + markerBuilder.Id + ")";

        doc.RootElement.AppendChild(line);

        // 6. Save the SVG.
        doc.Save("marker_example.svg");
    }
}
