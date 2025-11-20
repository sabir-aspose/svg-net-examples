using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Drawing;          // for Unit.FromDegrees
using Aspose.Svg.Builder;          // for SVGMarkerElementBuilder (optional)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <marker> element
        var marker = new SVGMarkerElementBuilder(doc)
                         .Id("arrow")
                         // set orient to a specific angle (45°)
                         .Orient(45.0, AngleUnits.Degrees)
                         .MarkerWidth(10)
                         .MarkerHeight(10)
                         .RefX(5).RefY(5)
                         .Build();

        // 3. (Alternative way – using the constant directly)
        //    Create the angle object and assign it with SetOrientToAngle
        //    SVGAngle angle = Unit.FromDegrees(45.0);
        //    marker.SetOrientToAngle(angle);
        //    // The above call internally uses SVG_MARKER_ORIENT_ANGLE

        // 4. Add a simple shape inside the marker (a triangle)
        var path = doc.CreateElementNS(SVGNamespace.SVG, "path");
        path.SetAttribute("d", "M0,0 L10,5 L0,10 Z");
        path.SetAttribute("fill", "red");
        marker.AppendChild(path);

        // 5. Append the marker to the <defs> section
        var defs = doc.CreateElementNS(SVGNamespace.SVG, "defs");
        defs.AppendChild(marker);
        doc.RootElement.AppendChild(defs);

        // 6. Draw a line that uses the marker as an end‑arrow
        var line = doc.CreateElementNS(SVGNamespace.SVG, "line");
        line.SetAttribute("x1", "20");
        line.SetAttribute("y1", "20");
        line.SetAttribute("x2", "180");
        line.SetAttribute("y2", "20");
        line.SetAttribute("stroke", "black");
        line.SetAttribute("stroke-width", "2");
        line.SetAttribute("marker-end", "url(#arrow)");
        doc.RootElement.AppendChild(line);

        // 7. Save the SVG
        doc.Save("marker_angle.svg");
    }
}
