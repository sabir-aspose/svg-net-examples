using System;
using Aspose.Svg;                 // Aspose.Svg namespace
using Aspose.Svg.Builder;        // PathBuilder lives here

class Program
{
    static void Main()
    {
        // 1. Create a new PathBuilder
        var pb = new PathBuilder();

        // 2. Move to the start point (absolute)
        pb.M(50, 150);

        // 3. Draw a straight line (relative) – just to have a preceding segment
        pb.Lr(100, 0);               // line to (150,150)

        // 4. Add a relative smooth quadratic‑bezier curve
        //    The curve ends 80 units to the right and 60 units up
        pb.Tr(80, -60);             // equivalent to SVG command "t 80 -60"

        // 5. Close the path (optional)
        pb.Z();

        // 6. Get the final path‑data string
        string d = pb.Build();

        Console.WriteLine("SVG path data: " + d);
        // Output: SVG path data: M 50 150 l 100 0 t 80 -60 z
    }
}
