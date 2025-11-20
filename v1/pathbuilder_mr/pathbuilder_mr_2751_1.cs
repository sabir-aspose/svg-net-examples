using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Builder;       // PathBuilder lives here

class Program
{
    static void Main()
    {
        // Create a new PathBuilder
        var pb = new PathBuilder();

        // 1. Absolute MoveTo (10,10) – sets the start point
        pb.M(10, 10);

        // 2. Relative MoveTo (20,0) – moves 20 units to the right
        pb.Mr(20, 0);

        // 3. LineTo (30,30) – draws a line from the current point
        pb.L(30, 30);

        // 4. Close the path
        pb.Z();

        // Build the final SVG path data string
        string pathData = pb.Build();

        Console.WriteLine("Generated path data:");
        Console.WriteLine(pathData);
        // Output: M10 10 m20 0 L30 30 Z
    }
}
