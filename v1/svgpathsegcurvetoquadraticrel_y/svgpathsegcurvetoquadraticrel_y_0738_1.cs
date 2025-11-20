using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new relative quadratic‑curve‑to segment.
        //    The constructor is parameter‑less – we set the needed values afterwards.
        var quadSeg = new SVGPathSegCurvetoQuadraticRel();

        // 2. Set the relative Y coordinate of the end point.
        quadSeg.Y = 35.0f;               // 35 units down from the current point

        // (Optional) you could also set X, X1, Y1 if you need a complete segment.
        // quadSeg.X = 50.0f;
        // quadSeg.X1 = 20.0f;
        // quadSeg.Y1 = 10.0f;

        // 3. Use the segment – for example, add it to a path’s segment list.
        var segList = new SVGPathSegList();   // empty list
        segList.Add(quadSeg);                 // add our segment

        // 4. Show the stored relative Y value.
        Console.WriteLine($"Relative Y of the quadratic segment = {quadSeg.Y}");
    }
}
