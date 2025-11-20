using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.DataTypes;      // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // Create a new matrix (identity by default)
        using (SVGMatrix matrix = new SVGMatrix())
        {
            // Apply a simple scale‑2 on X and scale‑0.5 on Y
            matrix.A = 2.0f;   // scale X
            matrix.D = 0.5f;   // scale Y

            // Add a translation of (30, 40)
            matrix.E = 30.0f;  // translate X
            matrix.F = 40.0f;  // translate Y

            // Print the matrix components
            Console.WriteLine("Matrix components:");
            Console.WriteLine($"A={matrix.A}, B={matrix.B}, C={matrix.C}, D={matrix.D}, E={matrix.E}, F={matrix.F}");

            // Use the built‑in string representation
            Console.WriteLine("String form: " + matrix.ToString());
        }   // matrix.Dispose() is called automatically here
    }
}
