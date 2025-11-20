using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a <marker> element with a 10‑pixel height (and 10‑pixel width)
        var marker = new SVGMarkerElementBuilder()
                         .MarkerWidth(10, LengthType.Px)
                         .MarkerHeight(10, LengthType.Px)   // <-- sets markerHeight
                         .MarkerUnits(MarkerUnits.UserSpaceOnUse)
                         .Build();

        // 3. Add a simple shape (a triangle) to the marker so it is visible
        var path = doc.CreateElementNS(SVGNamespace.SVG, "path");
        path.SetAttribute("d", "M0,0 L10,5 L0,10 Z");
        path.SetAttribute("fill", "red");
        marker.AppendChild(path);

        // 4. Put the marker into the <defs> section of the SVG
        var defs = doc.CreateElementNS(SVGNamespace.SVG, "defs");
        defs.AppendChild(marker);
        doc.DocumentElement.AppendChild(defs);

        // 5. Create a line that uses the marker at its end
        var line = doc.CreateElementNS(SVGNamespace.SVG, "line");
        line.SetAttribute("x1", "20");
        line.SetAttribute("y1", "20");
        line.SetAttribute("x2", "180");
        line.SetAttribute("y2", "20");
        line.SetAttribute("stroke", "black");
        line.SetAttribute("stroke-width", "2");
        line.SetAttribute("marker-end", $"url(#{marker.Id})"); // reference the marker
        doc.DocumentElement.AppendChild(line);

        // 6. Save the SVG
        doc.Save("marker-height-example.svg");
    }
}
