using System;
using Aspose.Svg.DataTypes;   // SVGMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // Create a new SVGMatrix (identity matrix)
        SVGMatrix matrix = new SVGMatrix();

        // Change a few components – the properties are confirmed in the docs
        matrix.A = 1.0f;   // scale X
        matrix.D = 1.0f;   // scale Y
        matrix.C = 0.5f;   // shear X
        matrix.E = 100f;   // translate X
        matrix.F = 50f;    // translate Y

        // Get the textual representation
        string description = matrix.ToString();

        // Output it
        Console.WriteLine("Matrix description: " + description);
    }
}
