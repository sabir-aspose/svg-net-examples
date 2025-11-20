using System.Collections.Generic;
using System.Drawing;                 // PointF
using Aspose.Svg;                     // general Aspose.Svg namespace
using Aspose.Svg.ImageVectorization;  // BezierPathBuilder

class Program
{
    static void Main()
    {
        // 1️⃣  Define a trace – a simple poly‑line that we want to smooth.
        var trace = new List<PointF>
        {
            new PointF(10, 10),
            new PointF(15, 12),
            new PointF(20, 18),
            new PointF(25, 25),
            new PointF(30, 30)
        };

        // 2️⃣  Create the builder and optionally set the allowed error.
        var builder = new BezierPathBuilder
        {
            ErrorThreshold = 0.5   // smaller → tighter fit, larger → fewer segments
        };

        // 3️⃣  Build the optimized SVG path data string.
        string svgPathData = builder.Build(trace);

        // 4️⃣  Use the path data – e.g., write it to console or embed in an SVG file.
        System.Console.WriteLine("Generated SVG path data:");
        System.Console.WriteLine(svgPathData);
    }
}
