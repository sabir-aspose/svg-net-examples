using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the segment.
        var path = new SVGPathElement(doc);

        // 3. Build an absolute arc segment (A command).
        //    Parameters: endX, endY, r1, r2, angle, largeArcFlag, sweepFlag
        SVGPathSegArcAbs arc = path.CreateSVGPathSegArcAbs(
            x: 100f,          // initial X end point
            y: 100f,          // initial Y end point
            r1: 50f,          // x‑axis radius
            r2: 50f,          // y‑axis radius
            angle: 0f,        // rotation of the ellipse
            largeArcFlag: true,
            sweepFlag: false);

        // 4. Change the X coordinate of the arc’s end point.
        arc.X = 150f;   // ← this uses SVGPathSegArcAbs.X

        // 5. Verify the change.
        Console.WriteLine($"Arc end point X = {arc.X}");   // prints 150

        // (Optional) Add the segment to the path’s segment list
        // and attach the path to the document if you want to save it.
        // path.PathSegList.Add(arc);
        // doc.Root.AppendChild(path);
    }
}
