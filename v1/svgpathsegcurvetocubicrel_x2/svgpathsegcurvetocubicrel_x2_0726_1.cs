using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a relative cubic‑Bézier segment (command “c”)
        var cubicSeg = new SVGPathSegCurvetoCubicRel
        {
            // First control point (relative)
            X1 = 20f,
            Y1 = 0f,

            // Second control point (relative) – we set X2 here
            X2 = 30f,   // <-- X2 controls the horizontal offset of the second control point
            Y2 = 10f,

            // End point of the curve (relative)
            X = 50f,
            Y = 0f
        };

        // 2. Put the segment into a path‑segment list
        SVGPathSegList segList = new SVGPathSegList(new List<SVGPathSeg> { cubicSeg });

        // 3. (Optional) Show the value we just set
        Console.WriteLine($"Second control‑point X offset (X2) = {cubicSeg.X2}");
    }
}
