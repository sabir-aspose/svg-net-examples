using System;
using System.Collections.Generic;
using System.Drawing;                 // for PointF
using Aspose.Svg;                     // core namespace
using Aspose.Svg.ImageVectorization;  // BezierPathBuilder lives here

class Program
{
    static void Main()
    {
        // 1. Sample trace – a rough hand‑drawn polyline
        var trace = new List<PointF>
        {
            new PointF(10, 10),
            new PointF(30, 15),
            new PointF(50, 40),
            new PointF(70, 35),
            new PointF(90, 60)
        };

        // 2. Create the builder and tune the error threshold
        var builder = new BezierPathBuilder();

        // Tighten the fit: allow only 5‑pixel deviation
        builder.ErrorThreshold = 5f;   // default would be 30

        // (optional) you can also limit iterations if needed
        // builder.MaxIterations = 20;

        // 3. Build the SVG path data string
        string svgPathData = builder.Build(trace);

        // 4. Output – you could embed this into an <path> element later
        Console.WriteLine("Generated SVG path data:");
        Console.WriteLine(svgPathData);
    }
}
