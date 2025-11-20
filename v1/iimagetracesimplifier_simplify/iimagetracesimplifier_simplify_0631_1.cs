using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg.ImageVectorization;      // ImageTraceSimplifier (implements IImageTraceSimplifier)

class Program
{
    static void Main()
    {
        // 1️⃣  Create a dense trace – a simple poly‑line that approximates a sine wave.
        var denseTrace = new List<PointF>();
        for (float x = 0; x <= 360; x += 5)               // many points
        {
            float rad = x * (float)Math.PI / 180f;
            denseTrace.Add(new PointF(x, (float)Math.Sin(rad) * 50f));
        }

        // 2️⃣  Initialise the simplifier (optional tolerance: 1.0 pixel)
        var simplifier = new ImageTraceSimplifier(tolerance: 1.0f);

        // 3️⃣  Reduce the trace
        IEnumerable<PointF> simpleTrace = simplifier.Simplify(denseTrace);

        // 4️⃣  Show the result
        Console.WriteLine("Original points : " + denseTrace.Count);
        Console.WriteLine("Simplified points: " + ((ICollection<PointF>)simpleTrace).Count);
        foreach (var p in simpleTrace)
            Console.WriteLine($"({p.X:F1}, {p.Y:F1})");
    }
}
