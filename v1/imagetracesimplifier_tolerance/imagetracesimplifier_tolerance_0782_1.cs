using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg.ImageVectorization;      // ImageTraceSimplifier

class Program
{
    static void Main()
    {
        // 1. Sample trace – a poly‑line that approximates a sine wave
        var rawTrace = new List<PointF>();
        for (int i = 0; i <= 100; i++)
        {
            float x = i;
            float y = (float)(50 * Math.Sin(i * Math.PI / 20) + 50);
            rawTrace.Add(new PointF(x, y));
        }

        // 2. Create a simplifier and set the tolerance
        var simplifier = new ImageTraceSimplifier();
        simplifier.Tolerance = 1.5f;   // more aggressive reduction (0‑4 range)

        // 3. Run the simplification
        IEnumerable<PointF> simplified = simplifier.Simplify(rawTrace);

        // 4. Output the result
        Console.WriteLine("Original points : " + rawTrace.Count);
        Console.WriteLine("Simplified points: " + (simplified as ICollection<PointF>)?.Count ??
                          new List<PointF>(simplified).Count);
    }
}
