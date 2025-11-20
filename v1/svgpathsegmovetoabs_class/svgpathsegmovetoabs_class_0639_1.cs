using System;
using System.Collections.Generic;
using Aspose.Svg;               // Core SVG types
using Aspose.Svg.Paths;        // Path‑segment types

class Program
{
    static void Main()
    {
        // 1️⃣ Create an absolute moveto segment:  M 120 80
        var moveTo = new SVGPathSegMovetoAbs
        {
            X = 120,   // absolute X coordinate
            Y = 80     // absolute Y coordinate
        };

        // 2️⃣ Put the segment into a path‑segment list
        var segList = new SVGPathSegList(new List<SVGPathSeg> { moveTo });

        // 3️⃣ Show the information that Aspose.SVG exposes
        Console.WriteLine($"Segment type (letter) : {moveTo.PathSegTypeAsLetter}");
        Console.WriteLine($"Segment type (enum)   : {moveTo.PathSegType}");
        Console.WriteLine($"Target point (X,Y)    : ({moveTo.X}, {moveTo.Y})");

        // 4️⃣ Clean up unmanaged resources
        moveTo.Dispose();
        segList.Dispose();
    }
}
