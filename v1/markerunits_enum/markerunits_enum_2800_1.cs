using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the MarkerUnits enum
using Aspose.Svg.Dom;              // SVG DOM classes

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document
        var doc = new SVGDocument();

        // 2. Create a <marker> element
        var marker = (SVGMarkerElement)doc.CreateElement("marker");
        //   – set its size (in user units)
        marker.SetAttribute("markerWidth", "10");
        marker.SetAttribute("markerHeight", "10");

        // 3. Choose the coordinate system for the marker size
        //    Here we use UserSpaceOnUse so the marker stays 10×10 regardless of stroke width
        marker.MarkerUnits.BaseVal = MarkerUnits.UserSpaceOnUse;

        // 4. Add a simple shape inside the marker (a triangle)
        var path = (SVGPathElement)doc.CreateElement("path");
        path.SetAttribute("d", "M0,0 L10,5 L0,10 Z");
        path.SetAttribute("fill", "red");
        marker.AppendChild(path);

        // 5. Append the marker to <defs>
        var defs = (SVGDefsElement)doc.CreateElement("defs");
        defs.AppendChild(marker);
        doc.RootElement.AppendChild(defs);

        // 6. Create a line that uses the marker as an end‑arrow
        var line = (SVGLineElement)doc.CreateElement("line");
        line.SetAttribute("x1", "20");
        line.SetAttribute("y1", "20");
        line.SetAttribute("x2", "180");
        line.SetAttribute("y2", "20");
        line.SetAttribute("stroke", "black");
        line.SetAttribute("stroke-width", "4");
        //  – reference the marker we just defined
        line.SetAttribute("marker-end", "url(#" + marker.Id + ")");
        doc.RootElement.AppendChild(line);

        // 7. Save the SVG
        doc.Save("marker_units_example.svg");
    }
}
