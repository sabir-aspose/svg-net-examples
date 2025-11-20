using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element that will hold our segments
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create a relative arc‑to segment (a)
        //    Parameters: x, y, r1, r2, angle, largeArcFlag, sweepFlag
        //    Here we use (30, 20) as the relative end point.
        SVGPathSegArcRel arc = path.CreateSVGPathSegArcRel(
            x: 30f,               // relative X offset (end point)
            y: 20f,               // relative Y offset (end point) – documented via method signature
            r1: 40f,              // x‑axis radius
            r2: 20f,              // y‑axis radius
            angle: 45f,           // rotation of the ellipse
            largeArcFlag: true,   // choose the large‑arc sweep
            sweepFlag: false);    // choose the counter‑clockwise direction

        // 4. (Optional) modify other properties after creation
        arc.R1 = 45f;                 // change x‑axis radius
        arc.R2 = 25f;                 // change y‑axis radius
        arc.Angle = 30f;              // new rotation angle
        arc.LargeArcFlag = false;     // use the small‑arc sweep
        arc.SweepFlag = true;         // clockwise direction

        // 5. Add the arc segment to the path’s segment list
        path.PathSegList.AppendItem(arc);

        // 6. Save the SVG file
        doc.Save("arc-relative.svg");
        Console.WriteLine("SVG saved – check arc-relative.svg");
    }
}
