using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class ArcR2Demo
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build an absolute arc segment (A command).
        //    Parameters: end‑point (x,y), radii (r1,r2), rotation angle,
        //    large‑arc flag, sweep flag.
        SVGPathSegArcAbs arc = path.CreateSVGPathSegArcAbs(
            x: 200f,          // end X
            y: 100f,          // end Y
            r1: 80f,          // x‑axis radius
            r2: 40f,          // y‑axis radius (initial value)
            angle: 0f,
            largeArcFlag: false,
            sweepFlag: true);

        // 4. Read the current y‑axis radius.
        Console.WriteLine($"Original R2 = {arc.R2}");

        // 5. Change the y‑axis radius – this widens the ellipse vertically.
        arc.R2 = 120f;
        Console.WriteLine($"Modified R2 = {arc.R2}");

        // 6. Put the segment into a path‑segment list and assign it to the <path>.
        var segList = new SVGPathSegList(new[] { arc });
        path.PathSegList = segList;   // PathSegList property is part of SVGPathElement.

        // 7. Save the SVG so you can see the result.
        doc.Save("ArcR2Demo.svg");
    }
}
