using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;   // for Unit and Angle

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a simple arrow marker.
        var marker = new MarkerBuilder()
            .SetId("arrow")
            // 3. Define the orientation: 45 degrees.
            .SetOrient(Unit.FromDegrees(45), AngleUnits.Degrees)
            .SetViewBox(0, 0, 10, 10)
            .SetMarkerWidth(10)
            .SetMarkerHeight(10)
            .Build();

        // 4. Add the marker to the document's defs section.
        doc.RootElement.AppendChild(marker);

        // 5. Draw a line that uses the marker.
        var line = new PathBuilder()
            .MoveTo(20, 20)
            .LineTo(180, 20)
            .SetStroke("black", 2)
            .SetMarkerEnd("url(#arrow)")
            .Build();

        doc.RootElement.AppendChild(line);

        // 6. Save the SVG.
        doc.Save("marker-orient.svg");
    }
}
