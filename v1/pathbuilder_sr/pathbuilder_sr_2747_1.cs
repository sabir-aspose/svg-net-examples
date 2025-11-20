using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a fresh PathBuilder.
        PathBuilder builder = new PathBuilder();

        // 2. Start at (50,50) – absolute move.
        builder.M(50, 50);

        // 3. Move relatively 20 units right and 30 units down.
        //    This is the “Mr” (relative Move‑To) command.
        builder.Mr(20, 30);

        // 4. Draw a line to (100,100) – absolute line.
        builder.L(100, 100);

        // 5. Close the sub‑path.
        builder.Z();

        // 6. Get the final SVG path data string.
        string pathData = builder.Build();

        Console.WriteLine("Generated path data:");
        Console.WriteLine(pathData);
        // Output: M50,50 m20,30 L100,100 Z
    }
}
