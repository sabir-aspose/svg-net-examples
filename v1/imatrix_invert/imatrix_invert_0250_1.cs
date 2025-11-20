using System;
using Aspose.Svg;                 // General Aspose.SVG namespace
using Aspose.Svg.Drawing;        // Contains IMatrix

class Program
{
    static void Main()
    {
        // Create a concrete matrix (Matrix implements IMatrix)
        IMatrix matrix = new Matrix();

        // Simple scaling matrix:  sx = 2,  sy = 3
        matrix.M11 = 2f;   // scale X
        matrix.M22 = 3f;   // scale Y
        matrix.M12 = matrix.M21 = matrix.M31 = matrix.M32 = 0f;

        Console.WriteLine("Original matrix elements:");
        PrintElements(matrix);

        // Make sure the matrix can be inverted
        if (matrix.IsInvertible)
        {
            matrix.Invert();                     // <-- the operation we are demonstrating
            Console.WriteLine("\nInverted matrix elements:");
            PrintElements(matrix);
        }
        else
        {
            Console.WriteLine("\nMatrix is not invertible.");
        }
    }

    static void PrintElements(IMatrix m)
    {
        float[] elems = m.GetElements();          // returns the 6 matrix values
        Console.WriteLine(string.Join(", ", elems));
    }
}
