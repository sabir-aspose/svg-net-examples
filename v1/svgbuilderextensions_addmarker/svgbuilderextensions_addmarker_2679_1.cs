using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document using the builder API
        var svgDoc = new SVGDocument();
        var root = svgDoc.RootElement;

        // 2. Add a <defs> section that contains the marker definition
        root.AddDefs(defs =>
        {
            defs.AddMarker(marker =>
            {
                // give the marker an id so it can be referenced later
                marker.Id("arrow");

                // basic marker geometry (size, viewBox, orientation)
                marker.MarkerUnits("strokeWidth");
                marker.MarkerWidth(10);
                marker.MarkerHeight(10);
                marker.RefX(0);
                marker.RefY(5);
                marker.Orient("auto");

                // the visual part of the marker – a simple triangle path
                marker.AddPath(p =>
                {
                    p.D("M0,0 L10,5 L0,10 Z");   // arrow shape
                    p.Fill("black");
                });
            });
        });

        // 3. Add a line that uses the marker at its end
        root.AddG(g =>
        {
            g.AddLine(line =>
            {
                line.X1(20).Y1(20).X2(180).Y2(20);
                line.Stroke("black").StrokeWidth(2);
                // Attach the previously defined marker
                line.MarkerEnd("arrow");
            });
        });

        // 4. Save the SVG file
        svgDoc.Save("marker-example.svg");
    }
}
