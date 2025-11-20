using System;
using Aspose.Svg.Drawing;   // IMatrix and concrete Matrix implementation

class Program
{
    static void Main()
    {
        // Create a new matrix (identity matrix by default)
        IMatrix matrix = new Matrix();

        // Show the default M22 value (should be 1 for an identity matrix)
        Console.WriteLine($"Default M22 = {matrix.M22}");

        // Change the Y‑scale component – make Y twice as large
        matrix.M22 = 2.0f;

        // Verify the change
        Console.WriteLine($"Modified M22 = {matrix.M22}");

        // Optional: use the matrix for a transformation (e.g., on an SVG element)
        // element.Transform = matrix;   // requires an actual SVG element
    }
}
