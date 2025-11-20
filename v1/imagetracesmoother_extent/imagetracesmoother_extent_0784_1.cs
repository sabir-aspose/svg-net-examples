using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg.ImageVectorization;      // ImageTraceSmoother, IImageTraceSmoother

class Program
{
    static void Main()
    {
        // 1. Simulated raw trace – a noisy sine wave
        var rawTrace = new List<PointF>();
        for (int x = 0; x <= 100; x++)
        {
            float y = (float)(Math.Sin(x * 0.1) * 20 + 50 + (new Random().NextDouble() - 0.5) * 5);
            rawTrace.Add(new PointF(x, y));
        }

        // 2. Create the smoother and set the extent (e.g., 8)
        IImageTraceSmoother smoother = new ImageTraceSmoother();
        ((ImageTraceSmoother)smoother).Extent = 8;   // valid range: 1‑20

        // 3. Apply smoothing
        IEnumerable<PointF> smoothedTrace = smoother.Smooth(rawTrace);

        // 4. Output a few points to show the effect
        Console.WriteLine("First 5 points after smoothing:");
        int i = 0;
        foreach (var pt in smoothedTrace)
        {
            Console.WriteLine($"({pt.X:F2}, {pt.Y:F2})");
            if (++i == 5) break;
        }
    }
}
