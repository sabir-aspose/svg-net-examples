using System;
using Aspose.Svg.Builder;   // contains AnimationSplineBuilder

class Program
{
    static void Main()
    {
        // 1. Create the builder
        var splineBuilder = new AnimationSplineBuilder();

        // 2. Add a cubic‑bezier curve.
        //    (x1, y1) = (0.25, 0.1)   first control point
        //    (x2, y2) = (0.25, 1.0)   second control point
        splineBuilder.AddSpline(0.25, 0.1, 0.25, 1.0);

        // 3. (Optional) chain more curves if needed:
        // splineBuilder.AddSpline(0.42, 0.0, 0.58, 1.0);

        // 4. Build the CSS string
        string cssTimingFunction = splineBuilder.Build();

        // 5. Use the string – here we just print it
        Console.WriteLine($"animation-timing-function: {cssTimingFunction};");
        // Output: animation-timing-function: cubic-bezier(0.25,0.1,0.25,1);
    }
}
