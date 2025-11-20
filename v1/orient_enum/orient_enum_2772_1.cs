using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;          // contains the Orient enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a marker (arrow head) that will be reused on a path
        var marker = (SVGMarkerElement)doc.CreateElementNS(SVGNamespace.SVG, "marker");
        marker.SetAttribute("id", "arrow");
        marker.SetAttribute("markerWidth", "10");
        marker.SetAttribute("markerHeight", "10");
        marker.SetAttribute("refX", "0");
        marker.SetAttribute("refY", "5");
        marker.SetAttribute("orient", Orient.Auto.ToString().ToLower()); // <-- using the enum

        // 3. Add a simple triangle shape inside the marker
        var path = (SVGPathElement)doc.CreateElementNS(SVGNamespace.SVG, "path");
        path.SetAttribute("d", "M0,0 L10,5 L0,10 Z"); // triangle
        path.SetAttribute("fill", "black");
        marker.AppendChild(path);
        doc.RootElement.AppendChild(marker);

        // 4. Create a path that uses the marker at its end
        var line = (SVGPathElement)doc.CreateElementNS(SVGNamespace.SVG, "path");
        line.SetAttribute("d", "M20,20 L180,20"); // horizontal line
        line.SetAttribute("stroke", "black");
        line.SetAttribute("stroke-width", "2");
        line.SetAttribute("marker-end", "url(#arrow)");
        doc.RootElement.AppendChild(line);

        // 5. Save the SVG – you will see the arrow pointing forward (Auto)
        doc.Save("arrow_auto.svg");

        // -----------------------------------------------------------------
        // 6. Change orientation to the reverse direction and save again
        marker.SetAttribute("orient", Orient.AutoStartReverse.ToString().ToLower());
        doc.Save("arrow_reverse.svg");
    }
}
