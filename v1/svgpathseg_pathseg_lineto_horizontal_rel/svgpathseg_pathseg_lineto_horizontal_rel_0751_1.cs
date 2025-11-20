using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Verify the constant that identifies the command
        ushort typeId = SVGPathSeg.PATHSEG_LINETO_HORIZONTAL_REL;
        Console.WriteLine($"Constant value: {typeId}");   // → 9 (value may vary)

        // 2. Create a relative horizontal‑lineto segment
        var horizSeg = new SVGPathSegLinetoHorizontalRel();

        // 3. Set the relative X offset (e.g., move 80 units to the right)
        horizSeg.X = 80;

        // 4. Inspect the segment
        Console.WriteLine($"Segment type (numeric) : {horizSeg.PathSegType}");
        Console.WriteLine($"Segment type (letter)  : {horizSeg.PathSegTypeAsLetter}");
        Console.WriteLine($"Relative X offset      : {horizSeg.X}");

        // 5. (Optional) add the segment to a path element – omitted because the
        //    exact API for adding a segment is not shown in the provided docs.
        //    The segment can be inserted into an SVGPathElement's PathSegList
        //    using the standard DOM methods when working with a full document.

        // Clean‑up
        horizSeg.Dispose();
    }
}
