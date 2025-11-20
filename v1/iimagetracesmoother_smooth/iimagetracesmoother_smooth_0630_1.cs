using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;      // IImageTraceSmoother, ImageTraceSmoother

class Program
{
    static void Main()
    {
        // 1. Raw trace – a jagged polyline that we want to smooth.
        var rawTrace = new List<PointF>
        {
            new PointF(0, 0), new PointF(10, 5), new PointF(20, -3),
            new PointF(30, 8), new PointF(40, 0), new PointF(50, 2)
        };

        // 2. Create the default smoother (parameterless ctor uses the default extent).
        IImageTraceSmoother smoother = new ImageTraceSmoother();

        // 3. Get the smoothed points.
        IEnumerable<PointF> smoothTrace = smoother.Smooth(rawTrace);

        // 4. Print the result (just to show it works).
        Console.WriteLine("Smoothed trace points:");
        foreach (var p in smoothTrace)
            Console.WriteLine($"({p.X}, {p.Y})");
    }
}
