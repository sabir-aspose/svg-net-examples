using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains AnimationSplineBuilder

class Program
{
    static void Main()
    {
        // 1. Create a builder for the animation timing function
        var splineBuilder = new AnimationSplineBuilder();

        // 2. Add a cubic‑Bezier curve.
        //    Here we use the classic “ease‑in‑out” control points.
        splineBuilder.AddSpline(0.42, 0.0, 0.58, 1.0);

        // 3. (Optional) add more segments – each call appends another curve
        // splineBuilder.AddSpline(0.25, 0.1, 0.25, 1.0);

        // 4. Build the CSS timing‑function string
        string timingFunction = splineBuilder.Build();

        // 5. Use the string where a CSS animation‑timing‑function is required.
        //    For demonstration we just print it.
        Console.WriteLine($"animation-timing-function: {timingFunction};");
        // Output: animation-timing-function: cubic-bezier(0.42,0,0.58,1);
    }
}
