using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element.
        var path = doc.CreateElement("path");
        doc.Root.AppendChild(path);

        // 3. Build a segment list for the path.
        var segList = new SVGPathSegList();

        // 4. Create a relative arc segment:
        //    rx = 50, ry = 50, xAxisRotation = 0,
        //    largeArcFlag = true, sweepFlag = false,
        //    dx = 100, dy = 0   (relative end point)
        var arc = new SVGPathSegArcRel
        {
            // radii
            R1 = 50,
            R2 = 50,
            // rotation of the ellipse's x‑axis
            Angle = 0,
            // choose the long way around the ellipse
            LargeArcFlag = true,
            // draw the arc counter‑clockwise
            SweepFlag = false,
            // relative end point (dx, dy)
            X = 100,
            Y = 0
        };

        // 5. Add the arc to the segment list and assign it to the <path>.
        segList.Add(arc);
        path.SetAttribute("d", segList.ToString());

        // 6. Save the SVG (optional – just to see the result).
        doc.Save("arc-example.svg");
        Console.WriteLine("SVG with a large‑arc flag created.");
    }
}
