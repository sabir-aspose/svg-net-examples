using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var document = new SVGDocument();

        // Build a <marker> element that will be used as an arrowhead
        var markerBuilder = new SVGMarkerElementBuilder()
            // Set the viewport size of the marker (10 px × 10 px)
            .MarkerWidth(10, LengthType.Px)
            .MarkerHeight(10, LengthType.Px)
            // Use user‑space coordinates so the size is independent of stroke width
            .MarkerUnits(MarkerUnits.UserSpaceOnUse);

        // (Optional) Add simple graphic content to the marker – a filled triangle
        // The builder inherits from SVGElementBuilder, so we can add a <path> directly.
        markerBuilder.Path("M0,0 L10,5 L0,10 Z")
                     .Fill("red");

        // Append the constructed <marker> to the SVG document’s <defs> section
        var defs = document.RootElement.AppendChild(document.CreateElement("defs"));
        defs.AppendChild(markerBuilder.Build());

        // Create a line that uses the marker as its end arrowhead
        var line = document.RootElement.AppendChild(document.CreateElement("line"));
        line.SetAttribute("x1", "20");
        line.SetAttribute("y1", "20");
        line.SetAttribute("x2", "180");
        line.SetAttribute("y2", "20");
        line.SetAttribute("stroke", "black");
        line.SetAttribute("stroke-width", "2");
        line.SetAttribute("marker-end", "url(#" + markerBuilder.Id + ")");

        // Save the SVG file
        document.Save("marker-example.svg");
    }
}
