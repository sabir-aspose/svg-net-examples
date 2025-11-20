using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.DataTypes;      // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // Create an identity matrix (a = d = 1, the rest = 0)
        SVGMatrix matrix = new SVGMatrix
        {
            A = 1f,
            B = 0f,
            C = 0f,
            D = 1f,
            E = 0f,   // initial horizontal translation
            F = 0f
        };

        Console.WriteLine($"Initial matrix: {matrix}");

        // Set the horizontal translation directly via the E property
        matrix.E = 150f;   // move 150 units to the right

        // You can also apply an additional translation using the Translate method
        SVGMatrix moved = matrix.Translate(30f, 0f); // +30 on X, 0 on Y

        Console.WriteLine($"After setting E = 150 and Translate(30,0): {moved}");
        Console.WriteLine($"Final horizontal translation (E) = {moved.E}");
    }
}
