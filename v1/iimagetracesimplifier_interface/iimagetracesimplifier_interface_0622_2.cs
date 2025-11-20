using System;
using System.Collections.Generic;
using System.Drawing;                 // PointF
using Aspose.Svg;                     // core namespace
using Aspose.Svg.ImageVectorization; // IImageTraceSimplifier & ImageTraceSimplifier

class Program
{
    static void Main()
    {
        // 1️⃣  Sample trace – a rough sine wave approximated by many points
        var rawTrace = new List<PointF>();
        for (float x = 0; x <= 6.28f; x += 0.1f)          // 0 … 2π
            rawTrace.Add(new PointF(x, (float)Math.Sin(x)));

        // 2️⃣  Create a simplifier (tolerance = 0.5 gives moderate reduction)
        IImageTraceSimplifier simplifier = new ImageTraceSimplifier(tolerance: 0.5f);
        // alternatively:
        // var simplifier = new ImageTraceSimplifier(); simplifier.Tolerance = 0.5f;

        // 3️⃣  Run the simplification
        IEnumerable<PointF> simplified = simplifier.Simplify(rawTrace);

        // 4️⃣  Show the result
        Console.WriteLine("Original points : " + rawTrace.Count);
        Console.WriteLine("Simplified points: " + (int)System.Linq.Enumerable.Count(simplified));

        foreach (var p in simplified)
            Console.WriteLine($"({p.X:F2}, {p.Y:F2})");
    }
}
