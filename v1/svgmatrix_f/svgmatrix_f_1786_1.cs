using System;
using Aspose.Svg.DataTypes;   // SVGMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // Create an identity matrix (a = d = 1, the rest = 0)
        SVGMatrix matrix = new SVGMatrix
        {
            A = 1f,  // scale X
            D = 1f,  // scale Y
            B = 0f,
            C = 0f,
            E = 0f,
            // Set the F component – vertical translation of 75 units
            F = 75f
        };

        // Show the matrix values
        Console.WriteLine("Matrix components:");
        Console.WriteLine($"A={matrix.A}, B={matrix.B}, C={matrix.C}, D={matrix.D}, E={matrix.E}, F={matrix.F}");

        // The ToString() implementation prints the matrix in a readable form
        Console.WriteLine("Matrix as string: " + matrix.ToString());
    }
}
