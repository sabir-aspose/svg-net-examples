using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg.ImageVectorization;      // ImageTraceSmoother

class Program
{
    static void Main()
    {
        // 1️⃣ Raw trace – a simple “zig‑zag” poly‑line.
        var rawPoints = new List<PointF>
        {
            new PointF(0, 0), new PointF(10, 5),
            new PointF(20, -5), new PointF(30, 5),
            new PointF(40, 0)
        };

        // 2️⃣ Create the smoother (default severity) and set neighbourhood size.
        var smoother = new ImageTraceSmoother();   // or new ImageTraceSmoother(severity: 3);
        smoother.Extent = 5;                       // value must be between 1 and 20

        // 3️⃣ Perform smoothing.
        IEnumerable<PointF> smoothed = smoother.Smooth(rawPoints);

        // 4️⃣ Output the result.
        Console.WriteLine("Smoothed points:");
        foreach (var p in smoothed)
            Console.WriteLine($"({p.X}, {p.Y})");
    }
}
