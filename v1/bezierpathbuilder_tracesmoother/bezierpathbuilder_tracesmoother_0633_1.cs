using System;
using System.Collections.Generic;
using System.Drawing;               // PointF
using Aspose.Svg;                  // core namespace
using Aspose.Svg.ImageVectorization; // BezierPathBuilder, IImageTraceSmoother

// A very simple (no‑op) smoother – in real code you would implement a
// smoothing algorithm inside the IImageTraceSmoother methods.
class MySmoother : IImageTraceSmoother
{
    // The interface members are not shown in the documentation,
    // so this class is only a placeholder to illustrate assignment.
    // Implement the required methods according to the actual API.
}

class Program
{
    static void Main()
    {
        // 1. Create a list of trace points (normally obtained from a raster image).
        var trace = new List<PointF>
        {
            new PointF(0, 0),
            new PointF(50, 10),
            new PointF(100, 0),
            new PointF(150, 30),
            new PointF(200, 0)
        };

        // 2. Initialise the Bézier path builder.
        var builder = new BezierPathBuilder();

        // 3. (Optional) Attach a custom smoother.
        builder.TraceSmoother = new MySmoother();   // or leave null for default behaviour

        // 4. Build the optimized SVG path data string.
        string svgPathData = builder.Build(trace);

        Console.WriteLine("Generated SVG path: " + svgPathData);
    }
}
