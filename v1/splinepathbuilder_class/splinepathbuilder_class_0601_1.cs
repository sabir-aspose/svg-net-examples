using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg;                         // basic Aspose.Svg namespace
using Aspose.Svg.ImageVectorization;      // SplinePathBuilder

class Program
{
    static void Main()
    {
        // 1. Define the points the curve must pass through
        var trace = new List<PointF>
        {
            new PointF(10, 80),
            new PointF(40, 10),
            new PointF(80, 120),
            new PointF(120, 30)
        };

        // 2. Create a builder – here we use a custom tension (0.5f)
        var builder = new SplinePathBuilder(tension: 0.5f);

        // (optional) you could replace the default smoother / simplifier:
        // builder.TraceSmoother = mySmoother;
        // builder.TraceSimplifier = mySimplifier;

        // 3. Build the SVG path data string
        string svgPath = builder.Build(trace);

        // 4. Show the result
        Console.WriteLine("Generated SVG path data:");
        Console.WriteLine(svgPath);
    }
}
