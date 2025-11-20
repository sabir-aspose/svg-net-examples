using System;
using Aspose.Svg;               // core namespace
using Aspose.Svg.Builder;      // contains AnimationSplineBuilder

class Program
{
    static void Main()
    {
        // 1. Create the builder
        var splineBuilder = new AnimationSplineBuilder();

        // 2. Add a cubic‑Bezier curve.
        //    (x1, y1) = first control point, (x2, y2) = second control point
        splineBuilder.AddSpline(0.25, 0.1, 0.25, 1.0);   // typical “ease” curve

        // 3. (Optional) add more segments if you need a piece‑wise spline
        // splineBuilder.AddSpline(0.42, 0.0, 0.58, 1.0); // “ease‑in‑out”

        // 4. Build the CSS‑ready string
        string cssTimingFunction = splineBuilder.Build();

        Console.WriteLine("CSS timing‑function: " + cssTimingFunction);
        // Example output: CSS timing-function: cubic-bezier(0.25,0.1,0.25,1)
    }
}
