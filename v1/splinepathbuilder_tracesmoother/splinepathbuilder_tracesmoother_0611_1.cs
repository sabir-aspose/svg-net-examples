using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg;                         // core types
using Aspose.Svg.ImageVectorization;      // SplinePathBuilder, IImageTraceSmoother

class Program
{
    static void Main()
    {
        // 1. Define a rough trace (e.g., a hand‑drawn polyline)
        var trace = new List<PointF>
        {
            new PointF(10, 10),
            new PointF(20, 30),
            new PointF(40, 25),
            new PointF(60, 50),
            new PointF(80, 40)
        };

        // 2. Create the builder
        var builder = new SplinePathBuilder();

        // 3. (Optional) assign a custom smoother.
        //    Here we just keep the default (null) – you could assign any
        //    class that implements IImageTraceSmoother.
        builder.TraceSmoother = null;   // no extra smoothing

        // 4. Build the SVG path data
        string svgPath = builder.Build(trace);

        // 5. Output the result
        Console.WriteLine("Generated SVG path:");
        Console.WriteLine(svgPath);
    }
}
