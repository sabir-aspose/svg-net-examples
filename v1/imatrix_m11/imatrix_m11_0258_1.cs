using System;
using Aspose.Svg.Drawing;          // Namespace that contains IMatrix

class Program
{
    static void Main()
    {
        // Assume we have an IMatrix instance – in real code it can be obtained
        // from an SVG element’s Transform or created via a concrete Matrix class.
        IMatrix matrix = GetSomeMatrix();   // placeholder for a real matrix

        // Set the first‑row‑first‑column value.
        // Here we make the matrix scale X‑coordinates by 2 (double size horizontally).
        matrix.M11 = 2.0f;

        // Read back the value to verify.
        Console.WriteLine($"M11 (scale‑X) = {matrix.M11}");
    }

    // -----------------------------------------------------------------
    // This helper only illustrates that an IMatrix instance must exist.
    // Replace it with the actual way you obtain a matrix in your app.
    // -----------------------------------------------------------------
    private static IMatrix GetSomeMatrix()
    {
        // Aspose.SVG provides concrete implementations of IMatrix (e.g., Matrix).
        // For the purpose of this minimal example we simply return a new instance.
        // The concrete type is not shown in the reference, but any class that
        // implements IMatrix can be used here.
        return new Aspose.Svg.Drawing.Matrix();   // concrete class implements IMatrix
    }
}
