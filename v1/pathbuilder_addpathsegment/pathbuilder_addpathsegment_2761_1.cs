using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new PathBuilder
        var builder = new PathBuilder();

        // Use the regular helper methods for the first part of the path
        builder.M(10, 10)          // Move to (10,10)
               .L(100, 10)         // Line to (100,10)
               .L(100, 100);       // Line to (100,100)

        // Add a custom segment – a quadratic‑bezier curve using the raw SVG syntax
        //   Q 150 150 200 100   (control point 150,150 ; end point 200,100)
        builder.AddPathSegment(" Q150 150 200 100");

        // Close the path
        builder.Z();

        // Get the final path‑data string
        string pathData = builder.Build();

        Console.WriteLine("SVG path data:");
        Console.WriteLine(pathData);
        // Output: M10 10 L100 10 L100 100 Q150 150 200 100 Z
    }
}
