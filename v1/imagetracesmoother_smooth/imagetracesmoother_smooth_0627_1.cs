using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;      // ImageTraceSmoother

class Program
{
    static void Main()
    {
        // 1. Sample trace points that might come from a raster‑to‑vector conversion.
        var rawTrace = new List<PointF>
        {
            new PointF(0, 0), new PointF(1, 0.2f), new PointF(2, 0.4f),
            new PointF(3, 0.6f), new PointF(4, 0.8f), new PointF(5, 1)
        };

        // 2. Create a smoother – you can optionally pass a severity (1‑20, default = 5).
        var smoother = new ImageTraceSmoother();          // default severity
        // var smoother = new ImageTraceSmoother(severity: 8); // custom severity

        // 3. (optional) Adjust the region extent used for neighbour queries.
        smoother.Extent = 5;   // value must be between 1 and 20

        // 4. Get the smoothed trace.
        IEnumerable<PointF> smoothTrace = smoother.Smooth(rawTrace);

        // 5. Show the result.
        Console.WriteLine("Smoothed points:");
        foreach (var p in smoothTrace)
            Console.WriteLine($"({p.X}, {p.Y})");
    }
}
