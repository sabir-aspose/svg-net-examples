using System;
using Aspose.Svg;
using Aspose.Svg.Paths;          // contains SVGPathSeg* classes

class Program
{
    static void Main()
    {
        // 1. Create an absolute smooth‑quadratic‑curveto segment (the “T” command)
        var smoothSeg = new SVGPathSegCurvetoQuadraticSmoothAbs
        {
            // 2. Set the absolute end‑point coordinates.
            //    X – horizontal position, Y – vertical position.
            X = 150f,          // absolute X coordinate
            Y = 75f            // <-- the property we are interested in
        };

        // 3. Show that the values are stored correctly.
        Console.WriteLine($"Segment type letter : {smoothSeg.PathSegTypeAsLetter}");
        Console.WriteLine($"End point (X, Y)    : ({smoothSeg.X}, {smoothSeg.Y})");

        // (Optional) Add the segment to a path‑segment list if you are building a full path.
        var segList = new SVGPathSegList { smoothSeg };
        // The list can later be assigned to an SVGPathElement.PathSegList property.
    }
}
