using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg.ImageVectorization;      // ImageTraceSimplifier

class Program
{
    static void Main()
    {
        // 1. Original trace – a rough poly‑line approximating a curve
        IEnumerable<PointF> rawTrace = new[]
        {
            new PointF(0, 0),
            new PointF(10, 2),
            new PointF(20, 5),
            new PointF(30, 9),
            new PointF(40, 15),
            new PointF(50, 25)
        };

        // 2. Create a simplifier (optional tolerance: 1.5f)
        var simplifier = new ImageTraceSimplifier(tolerance: 1.5f);

        // 3. Reduce the number of points
        IEnumerable<PointF> simplified = simplifier.Simplify(rawTrace);

        // 4. Show the result
        Console.WriteLine("Simplified trace points:");
        foreach (var p in simplified)
            Console.WriteLine($"({p.X}, {p.Y})");
    }
}
