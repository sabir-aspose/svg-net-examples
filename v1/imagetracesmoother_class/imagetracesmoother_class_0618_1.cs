using System;
using System.Collections.Generic;
using System.Drawing;               // PointF
using Aspose.Svg.ImageVectorization; // ImageTraceSmoother

class Program
{
    static void Main()
    {
        // 1️⃣  Create a raw trace – normally this would come from the
        //    vectorisation pipeline, here we just mock a jagged line.
        var rawTrace = new List<PointF>
        {
            new PointF(0, 0),
            new PointF(1, 2),
            new PointF(2, 1),
            new PointF(3, 3),
            new PointF(4, 2)
        };

        // 2️⃣  Initialise the smoother (default severity)
        var smoother = new ImageTraceSmoother();

        // Optional: tighten or loosen the neighbourhood used for smoothing.
        // Allowed range is 1‑20; larger values give smoother results.
        smoother.Extent = 5;

        // 3️⃣  Apply smoothing – the method returns a new IEnumerable<PointF>.
        IEnumerable<PointF> smoothTrace = smoother.Smooth(rawTrace);

        // 4️⃣  Show the result
        Console.WriteLine("Smoothed trace points:");
        foreach (var p in smoothTrace)
            Console.WriteLine($"({p.X}, {p.Y})");
    }
}
