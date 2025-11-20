using System;
using Aspose.Svg.Builder;   // PathBuilder lives in this namespace

class Program
{
    static void Main()
    {
        // Create a new builder
        var builder = new PathBuilder();

        // Build a simple triangle:
        //   M 10,10   – move to (10,10)
        //   L 100,10  – line to (100,10)
        //   L 55,80   – line to (55,80)
        //   Z         – close the path
        string pathData = builder
            .M(10, 10)   // Move To (absolute)
            .L(100, 10)  // Line To (absolute)
            .L(55, 80)   // Line To (absolute)
            .Z()         // Close Path
            .Build();    // Get the final "d" string

        Console.WriteLine($"Path data: {pathData}");
        // Output: Path data: M10 10 L100 10 L55 80 Z
    }
}
