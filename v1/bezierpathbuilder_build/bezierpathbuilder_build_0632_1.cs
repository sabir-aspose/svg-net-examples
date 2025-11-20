using System;
using System.Collections.Generic;
using System.Drawing;               // for PointF
using Aspose.Svg;                  // core namespace
using Aspose.Svg.ImageVectorization; // BezierPathBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣  Define a simple trace – a rough “V” shape.
        var trace = new List<PointF>
        {
            new PointF(10, 10),
            new PointF(20, 30),
            new PointF(30, 10)
        };

        // 2️⃣  Create the builder and (optionally) set the tolerance.
        var builder = new BezierPathBuilder
        {
            // Maximum allowed deviation (in user units) from the original points.
            ErrorThreshold = 0.5
        };

        // 3️⃣  Build the optimized SVG path data.
        string svgPathData = builder.Build(trace);

        // 4️⃣  Use the path data – here we just print it.
        Console.WriteLine("Generated SVG path:");
        Console.WriteLine(svgPathData);
        // Example output: M10,10 C15,20 15,20 20,30 C25,20 25,20 30,10
    }
}
