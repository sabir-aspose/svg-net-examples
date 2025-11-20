using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Builder;        // ClipPathBuilder lives here

class Program
{
    static void Main()
    {
        // 1. Create a builder and define a polygon (a simple rectangle here)
        var clipBuilder = new ClipPathBuilder()
            .Polygon(
                0, 0,      // point 1 (x1, y1)
                200, 0,    // point 2 (x2, y2)
                200, 150,  // point 3 (x3, y3)
                0, 150);   // point 4 (x4, y4)

        // 2. Build the CSS clip‑path string
        string clipPathValue = clipBuilder.Build();

        // 3. Use the value – here we just print it
        Console.WriteLine($"clip-path: {clipPathValue}");
        // Output: clip-path: polygon(0 0, 200 0, 200 150, 0 150)
    }
}
