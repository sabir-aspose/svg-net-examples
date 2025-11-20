using System;
using Aspose.Svg.Builder;   // PathBuilder lives in this namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new builder
        var builder = new PathBuilder();

        // 2️⃣ Build a simple shape:
        //    M 10,10   → move to (10,10)   (no line drawn)
        //    L 120,10  → line to (120,10)
        //    L 120,80  → line to (120,80)
        //    Z         → close the path (back to (10,10))
        string pathData = builder
            .M(10, 10)      // Move‑to
            .L(120, 10)     // Line‑to
            .L(120, 80)     // Line‑to
            .Z()            // Close path
            .Build();       // Get the final “d” attribute value

        Console.WriteLine("SVG path data: " + pathData);
        // Output: SVG path data: M10 10 L120 10 L120 80 Z
    }
}
