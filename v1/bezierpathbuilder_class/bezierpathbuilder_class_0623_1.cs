using System;
using System.Collections.Generic;
using System.Drawing;                 // PointF
using Aspose.Svg.ImageVectorization; // BezierPathBuilder

class Program
{
    static void Main()
    {
        // 1️⃣  Sample trace – a hand‑drawn line that we want to vectorise
        var trace = new List<PointF>
        {
            new PointF(0, 0),
            new PointF(10, 5),
            new PointF(20, 0),
            new PointF(30, 5),
            new PointF(40, 0)
        };

        // 2️⃣  Create the builder and optionally set the allowed error
        var builder = new BezierPathBuilder
        {
            ErrorThreshold = 0.8   // max distance (in user units) a point may deviate
        };

        // 3️⃣  Build the optimized SVG path data
        string svgPathData = builder.Build(trace);

        // 4️⃣  Use the path data – here we just print it
        Console.WriteLine("d = \"" + svgPathData + "\"");
    }
}
