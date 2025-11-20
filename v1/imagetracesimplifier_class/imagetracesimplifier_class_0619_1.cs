using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg.ImageVectorization;      // ImageTraceSimplifier

class Program
{
    static void Main()
    {
        // 1️⃣  Sample trace – a rough “zig‑zag” poly‑line.
        var rawTrace = new List<PointF>
        {
            new PointF(0, 0), new PointF(10, 5), new PointF(20, -2),
            new PointF(30, 4), new PointF(40, 0), new PointF(50, 3)
        };

        // 2️⃣  Create the simplifier. 0.5f is a typical tolerance (0‑4 range).
        var simplifier = new ImageTraceSimplifier(tolerance: 0.5f);
        // optional – you can also set the property after construction:
        // simplifier.Tolerance = 0.5f;

        // 3️⃣  Run the simplification.
        IEnumerable<PointF> simplified = simplifier.Simplify(rawTrace);

        // 4️⃣  Output the reduced points.
        Console.WriteLine("Simplified trace points:");
        foreach (var p in simplified)
            Console.WriteLine($"({p.X}, {p.Y})");
    }
}
