using System;
using Aspose.Svg.Builder;   // PathBuilder lives here

class Program
{
    static void Main()
    {
        // Build a simple closed triangle: M0,0 L100,0 L50,80 Z
        var pathBuilder = new PathBuilder()
            .M(0, 0)          // Move to the first vertex
            .L(100, 0)        // Line to the second vertex
            .L(50, 80)        // Line to the third vertex
            .Z();             // Close the path (line back to 0,0)

        // Get the resulting SVG path data string
        string pathData = pathBuilder.Build();

        Console.WriteLine("Generated path data:");
        Console.WriteLine(pathData);
        // Output: M0 0 L100 0 L50 80 Z
    }
}
