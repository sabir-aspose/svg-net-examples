using System;
using Aspose.Svg.Builder;   // PathBuilder lives in this namespace

class Program
{
    static void Main()
    {
        // Create a new builder and compose a simple shape:
        //   M 10,10   – move to (10,10)
        //   L 100,10  – line to (100,10)
        //   L 100,100 – line to (100,100)
        //   Z         – close the path
        var builder = new PathBuilder()
                          .M(10, 10)      // absolute Move To
                          .L(100, 10)     // absolute Line To
                          .L(100, 100)    // absolute Line To
                          .Z();           // Close Path

        // Get the SVG path data string
        string pathData = builder.Build();

        // Output – you could assign this to the “d” attribute of an <path> element
        Console.WriteLine("Generated path data: " + pathData);
        // Result: M10 10 L100 10 L100 100 Z
    }
}
