using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // -----------------------------------------------------------------
        // Build a <marker> element
        // -----------------------------------------------------------------
        var markerBuilder = new SVGMarkerElementBuilder(doc)
            .MarkerUnits(MarkerUnits.UserSpaceOnUse)   // <-- set coordinate system
            .MarkerWidth(12, LengthType.Px)            // width of the marker viewport
            .MarkerHeight(12, LengthType.Px);          // height of the marker viewport

        // The builder now contains a fully‑configured <marker> element.
        // Append it to a <defs> section so it can be referenced later.
        var defs = doc.RootElement.GetElementsByTagName("defs")[0] as SVGDefsElement;
        defs.AppendChild(markerBuilder.Build());   // Build() creates the actual SVGMarkerElement

        // -----------------------------------------------------------------
        // Use the marker on a line (optional – shows how the marker is referenced)
        // -----------------------------------------------------------------
        var line = new SVGLineElement(doc)
        {
            X1 = 10, Y1 = 10,
            X2 = 200, Y2 = 10,
            Stroke = new SVGPaint("black"),
            StrokeWidth = 2,
            // Reference the marker we just created (by its generated id)
            MarkerEnd = new SVGPaint($"url(#{markerBuilder.Id})")
        };
        doc.RootElement.AppendChild(line);

        // Save the SVG (optional)
        doc.Save("marker-example.svg");
    }
}
