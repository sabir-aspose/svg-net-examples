using System;
using System.Collections.Generic;
using System.Drawing;               // for PointF
using Aspose.Svg;                  // core namespace
using Aspose.Svg.ImageVectorization; // BezierPathBuilder lives here

class Program
{
    static void Main()
    {
        // 1. Create a simple trace – a poly‑line that we want to convert to a smooth SVG path
        IEnumerable<PointF> trace = new[]
        {
            new PointF(0, 0),
            new PointF(20, 30),
            new PointF(40, 10),
            new PointF(60, 40),
            new PointF(80, 0)
        };

        // 2. Initialise the builder
        var builder = new BezierPathBuilder();

        // 3. Optional: tighten or loosen the fitting error (default = 30)
        builder.ErrorThreshold = 15f;   // max deviation in user units

        // 4. Limit the number of least‑squares iterations (default = 30)
        builder.MaxIterations = 10;     // try fewer iterations for faster processing

        // 5. Build the SVG path data string
        string svgPathData = builder.Build(trace);

        // 6. Output the result (you could embed it into an <path> element later)
        Console.WriteLine("Generated SVG path:");
        Console.WriteLine(svgPathData);
    }
}
