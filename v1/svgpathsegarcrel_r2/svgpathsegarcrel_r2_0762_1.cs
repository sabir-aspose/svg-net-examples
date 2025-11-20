using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class ArcR2Demo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold our arc segment.
        var path = doc.CreateElement("path") as SVGPathElement;

        // 3. Build a relative arc segment (a) with initial parameters.
        //    x, y – end point relative to the current point
        //    r1, r2 – x‑ and y‑axis radii
        //    angle – rotation of the ellipse (degrees)
        //    largeArcFlag, sweepFlag – boolean flags per SVG spec
        SVGPathSegArcRel arc = path.CreateSVGPathSegArcRel(
            x: 100f,          // relative X of end point
            y: 0f,            // relative Y of end point
            r1: 50f,          // x‑axis radius
            r2: 30f,          // y‑axis radius (initial value)
            angle: 0f,
            largeArcFlag: false,
            sweepFlag: true);

        // 4. Read the current y‑radius.
        Console.WriteLine($"Initial R2 (y‑radius) = {arc.R2}");

        // 5. Change the y‑radius – make the arc taller.
        arc.R2 = 80f;
        Console.WriteLine($"Modified R2 (y‑radius) = {arc.R2}");

        // 6. Add the segment to the path’s segment list.
        //    The PathSegList constructor accepts an IEnumerable<SVGPathSeg>.
        path.PathSegList = new SVGPathSegList(new[] { arc });

        // 7. Append the path to the SVG document and save.
        doc.RootElement.AppendChild(path);
        doc.Save("ArcR2Demo.svg");
    }
}
