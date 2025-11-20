using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg.ImageVectorization;      // ImageTraceSimplifier

class Program
{
    static void Main()
    {
        // 1. Sample trace – a noisy straight line (0,0) → (10,0)
        var rawTrace = new List<PointF>();
        for (int i = 0; i <= 10; i++)
            rawTrace.Add(new PointF(i, (float)(Math.Sin(i) * 0.2))); // small jitter

        // 2. Create a simplifier with a tolerance of 0.5 (default = 0)
        var simplifier = new ImageTraceSimplifier(tolerance: 0.5f);
        // optional: simplifier.Tolerance = 0.5f;   // same effect

        // 3. Simplify the trace
        IEnumerable<PointF> simplified = simplifier.Simplify(rawTrace);

        // 4. Output the reduced points
        Console.WriteLine("Simplified points:");
        foreach (var p in simplified)
            Console.WriteLine($"({p.X:F2}, {p.Y:F2})");
    }
}
