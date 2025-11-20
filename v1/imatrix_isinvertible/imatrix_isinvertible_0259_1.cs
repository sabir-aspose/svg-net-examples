using System;
using Aspose.Svg.Drawing;          // IMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // Create a new matrix (identity by default)
        IMatrix matrix = new Matrix();

        // Apply a scaling transformation – this matrix is invertible
        matrix.M11 = 2.0f;   // scale X
        matrix.M22 = 3.0f;   // scale Y

        Console.WriteLine($"IsInvertible? {matrix.IsInvertible}");

        if (matrix.IsInvertible)
        {
            // Invert the matrix and show the new elements
            matrix.Invert();
            float[] elems = matrix.GetElements();
            Console.WriteLine("Inverted matrix elements:");
            Console.WriteLine(string.Join(", ", elems));
        }
    }
}
