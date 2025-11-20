using System;
using System.Collections.Generic;
using System.Drawing;               // PointF
using Aspose.Svg;                  // Aspose.Svg namespace
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1️⃣ Raw trace – a jagged poly‑line that might come from an image‑tracer
        var rawTrace = new List<PointF>
        {
            new PointF(0, 0),
            new PointF(5, 2),
            new PointF(10, -1),
            new PointF(15, 3),
            new PointF(20, 0)
        };

        // 2️⃣ Create a smoother (severity = 2 gives a moderate smoothing)
        IImageTraceSmoother smoother = new ImageTraceSmoother(severity: 2);

        // 3️⃣ Get the smoothed trace
        IEnumerable<PointF> smoothTrace = smoother.Smooth(rawTrace);

        // 4️⃣ Output the result
        Console.WriteLine("Smoothed points:");
        foreach (var p in smoothTrace)
            Console.WriteLine($"({p.X:F2}, {p.Y:F2})");
    }
}
