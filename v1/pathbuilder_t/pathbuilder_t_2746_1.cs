using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new PathBuilder
        var pb = new PathBuilder();

        // 1. Move to the start point (10,10)
        pb.M(10, 10);

        // 2. Draw a straight line to (60,10)
        pb.L(60, 10);

        // 3. Add a smooth quadratic Bézier curve that ends at (110,60)
        //    The control point is inferred from the previous segment.
        pb.T(110, 60);

        // 4. Close the shape
        pb.Z();

        // 5. Get the final SVG path data string
        string pathData = pb.Build();

        Console.WriteLine("Generated path data:");
        Console.WriteLine(pathData);
        // Output: M10 10 L60 10 T110 60 Z
    }
}
