using System;
using Aspose.Svg.DataTypes;   // SVGMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // Create a new identity matrix (a = d = 1, all others = 0)
        SVGMatrix matrix = new SVGMatrix
        {
            A = 1f,  // scale X
            B = 0f,
            C = 0f,  // <-- default value, we will change it
            D = 1f,  // scale Y
            E = 0f,
            F = 0f
        };

        // Set the C component – this adds a horizontal shear
        matrix.C = 0.5f;   // 0.5 means x‑coordinates are shifted by 0.5 · y

        // Show the matrix contents
        Console.WriteLine("Matrix after setting C:");
        Console.WriteLine(matrix.ToString());   // prints something like "[1, 0, 0.5, 1, 0, 0]"
    }
}
