using System;
using Aspose.Svg;
using Aspose.Svg.Paths;          // contains SVGPathSeg

class Program
{
    static void Main()
    {
        // 1️⃣ The numeric value that represents an absolute quadratic Bézier curveto.
        ushort quadraticAbs = SVGPathSeg.PATHSEG_CURVETO_QUADRATIC_ABS;
        Console.WriteLine($"Constant value: {quadraticAbs}");

        // 2️⃣ Build a path data string that uses the 'Q' command.
        //    Move to (10,10) then draw a quadratic curve with control point (50,0)
        //    ending at (100,100).
        string pathData = "M10 10 Q50 0 100 100";
        Console.WriteLine($"Path data: {pathData}");

        // 3️⃣ (Illustrative) Checking a parsed segment’s type.
        //    Assume `seg` is an SVGPathSeg obtained from a parsed SVG document.
        SVGPathSeg seg = GetSampleSegment();          // placeholder – not part of the demo
        if (seg != null && seg.PathSegType == SVGPathSeg.PATHSEG_CURVETO_QUADRATIC_ABS)
        {
            // The segment is a 'Q' (absolute quadratic Bézier) command.
            Console.WriteLine("The segment is an absolute quadratic Bézier curveto (Q).");
        }
    }

    // -------------------------------------------------------------------------
    // Helper stub – in real code you would obtain a segment from an SVG document
    // via Aspose.SVG’s parsing API (e.g., SvgDocument.Load(...).RootElement...).
    // -------------------------------------------------------------------------
    static SVGPathSeg GetSampleSegment()
    {
        // Not implemented for this minimal example.
        return null;
    }
}
