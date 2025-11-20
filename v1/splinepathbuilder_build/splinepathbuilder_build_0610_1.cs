using System;
using System.Collections.Generic;
using System.Drawing;               // PointF
using Aspose.Svg;                  // core namespace
using Aspose.Svg.ImageVectorization; // SplinePathBuilder

class Program
{
    static void Main()
    {
        // 1. Define the points that the spline must pass through
        var trace = new List<PointF>
        {
            new PointF(10, 80),
            new PointF(30, 20),
            new PointF(70, 50),
            new PointF(90, 10)
        };

        // 2. Create a builder – you can also pass a custom tension (e.g. 0.3f)
        var builder = new SplinePathBuilder();   // default tension

        // 3. Build the SVG path data string
        string pathData = builder.Build(trace);

        // 4. Use the path data – here we just print it
        Console.WriteLine("d = \"" + pathData + "\"");
        // Example output: d = "M10,80 C15,55 25,35 30,20 C45,35 60,45 70,50 C80,45 85,30 90,10"
    }
}
