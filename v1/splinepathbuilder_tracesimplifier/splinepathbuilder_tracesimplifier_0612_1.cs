using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    // Very simple trace‑simplifier that just returns the original trace.
    // In a real scenario you would implement a proper algorithm.
    class PassThroughSimplifier : IImageTraceSimplifier
    {
        public IEnumerable<PointF> Simplify(IEnumerable<PointF> trace)
        {
            // No modification – just return the input points.
            return trace;
        }
    }

    static void Main()
    {
        // 1. Create a list of points that represent the trace.
        var trace = new List<PointF>
        {
            new PointF(10, 10),
            new PointF(30, 50),
            new PointF(60, 20),
            new PointF(90, 80)
        };

        // 2. Initialise the spline builder.
        var splineBuilder = new SplinePathBuilder();

        // 3. Assign a trace‑simplifier (any IImageTraceSimplifier implementation).
        splineBuilder.TraceSimplifier = new PassThroughSimplifier();

        // 4. Build the SVG path data string.
        string svgPathData = splineBuilder.Build(trace);

        // 5. Output the result.
        Console.WriteLine("Generated SVG path: " + svgPathData);
    }
}
