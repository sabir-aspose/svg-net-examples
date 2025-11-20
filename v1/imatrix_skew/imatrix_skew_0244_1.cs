using System;
using System.Drawing;                 // PointF
using Aspose.Svg.Drawing;             // IMatrix and its implementation

class Program
{
    static void Main()
    {
        // 1. Create a matrix (the concrete class implements IMatrix)
        IMatrix matrix = new Matrix();   // Matrix implements IMatrix

        // 2. Apply a skew: 30° on X‑axis, 15° on Y‑axis
        matrix.Skew(30f, 15f);

        // 3. Transform a sample point (10, 20) using the skewed matrix
        PointF original = new PointF(10f, 20f);
        PointF transformed = matrix.TransformPoint(original);

        // 4. Show the result
        Console.WriteLine($"Original : ({original.X}, {original.Y})");
        Console.WriteLine($"Skewed   : ({transformed.X:F2}, {transformed.Y:F2})");
    }
}
