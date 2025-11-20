using System;
using Aspose.Svg.Drawing;   // IMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // Assume we already have a matrix instance (e.g. from a SVG element’s transform)
        IMatrix matrix = GetSomeMatrix();   // <-- obtain an IMatrix from your SVG code

        // Change the matrix so it is no longer the identity matrix
        matrix.M11 = 2.0f;   // scale X by 2
        matrix.M22 = 0.5f;   // scale Y by 0.5

        Console.WriteLine($"Before Reset – IsIdentity: {matrix.IsIdentity}");

        // Reset the matrix back to the identity matrix
        matrix.Reset();

        Console.WriteLine($"After Reset – IsIdentity: {matrix.IsIdentity}");
        // Optional: display the raw elements
        float[] elems = matrix.GetElements();
        Console.WriteLine($"Elements: [{string.Join(", ", elems)}]");
    }

    // Placeholder – replace with real code that returns an IMatrix,
    // for example: svgElement.Transform.Matrix or a matrix created by a factory.
    static IMatrix GetSomeMatrix()
    {
        // The concrete implementation is provided by Aspose.SVG internally.
        // Here we just return a default matrix (identity) for the demo.
        // In real usage you would obtain it from a SVG object.
        return new Aspose.Svg.Drawing.Matrix();   // concrete class implements IMatrix
    }
}
