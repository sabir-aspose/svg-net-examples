using System;
using System.Collections.Generic;
using System.Drawing;                 // PointF
using Aspose.Svg;                     // SVGPathSeg
using Aspose.Svg.ImageVectorization;  // IPathBuilder

// A very simple custom implementation – in real code you would use one of
// Aspose.SVG’s built‑in builders (e.g. ImageTraceSimplifier) that already
// implement IPathBuilder.
class SimplePathBuilder : IPathBuilder
{
    public SVGPathSeg Build(IEnumerable<PointF> points)
    {
        // Create a new path segment and start with a "move to" the first point.
        var path = new SVGPathSeg();
        using (var enumerator = points.GetEnumerator())
        {
            if (!enumerator.MoveNext())
                return path;                     // empty input → empty path

            // Move to the first point
            path.MoveTo(enumerator.Current.X, enumerator.Current.Y);

            // Add straight lines to the remaining points
            while (enumerator.MoveNext())
                path.LineTo(enumerator.Current.X, enumerator.Current.Y);
        }

        // Close the path (optional – depends on the shape you need)
        path.ClosePath();

        return path;
    }
}

class Program
{
    static void Main()
    {
        // Sample trace points that form a triangle
        var trace = new List<PointF>
        {
            new PointF(10, 10),
            new PointF(100, 10),
            new PointF(55, 80),
            new PointF(10, 10)   // repeat first point to close the shape
        };

        IPathBuilder builder = new SimplePathBuilder();
        SVGPathSeg svgPath = builder.Build(trace);

        // The resulting SVGPathSeg can now be attached to an SVG <path> element,
        // saved to a file, etc. (not shown here).
        Console.WriteLine("Path data: " + svgPath.Data);
    }
}
