using System;
using Aspose.Svg.Builder;   // namespace that contains AnimationSplineBuilder

class Program
{
    static void Main()
    {
        // Create a builder and define two Bézier curves
        var spline = new AnimationSplineBuilder()
                         .AddSpline(0.42, 0.0, 0.58, 1.0)   // ease‑in‑out
                         .AddSpline(0.0, 0.0, 1.0, 1.0);   // linear (optional)

        // Get the CSS‑compatible string
        string timingFunction = spline.Build();

        Console.WriteLine("animation-timing-function: " + timingFunction);
        // Output: animation-timing-function: cubic-bezier(0.42,0,0.58,1),cubic-bezier(0,0,1,1)
    }
}
