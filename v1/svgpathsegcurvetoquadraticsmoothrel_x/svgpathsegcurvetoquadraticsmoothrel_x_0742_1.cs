using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new relative smooth‑quadratic‑curve segment (t command)
        var quadSmoothSeg = new SVGPathSegCurvetoQuadraticSmoothRel();

        // 2. Set the relative end‑point coordinates
        quadSmoothSeg.X = 30.0f;   // 30 units to the right of the current point
        quadSmoothSeg.Y = 15.0f;   // 15 units down from the current point

        // 3. (Optional) Inspect the values
        Console.WriteLine($"Segment type: {quadSmoothSeg.PathSegTypeAsLetter}"); // prints "t"
        Console.WriteLine($"Relative X: {quadSmoothSeg.X}");
        Console.WriteLine($"Relative Y: {quadSmoothSeg.Y}");

        // 4. Add the segment to a path‑segment list (if you need to build a full path)
        var segList = new SVGPathSegList();
        // The SVGPathSegList class does not expose an Add method in the documented API,
        // but you can initialise it with an IEnumerable<SVGPathSeg>:
        var fullList = new SVGPathSegList(new SVGPathSeg[] { quadSmoothSeg });

        // 5. Use the list when creating an SVG <path> element (illustrative only)
        // var path = new SVGPathElement { D = fullList };
    }
}
