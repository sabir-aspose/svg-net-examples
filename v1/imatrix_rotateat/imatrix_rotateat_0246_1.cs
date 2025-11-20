using System;
using System.Drawing;                     // PointF
using Aspose.Svg.Drawing;                 // IMatrix, Matrix, WebMatrixOrder

class RotateAtDemo
{
    static void Main()
    {
        // 1. Create an identity matrix (the concrete type that implements IMatrix)
        IMatrix matrix = new Matrix();      // Matrix implements IMatrix

        // 2. Define the rotation: 30° around the point (150, 80)
        float angle = 30f;
        PointF pivot = new PointF(150f, 80f);

        // 3. Apply the rotation (using the overload without order)
        matrix.RotateAt(angle, pivot);

        // 4. Transform a sample point to see the effect
        PointF original = new PointF(200f, 80f);   // point on the right of the pivot
        PointF transformed = matrix.TransformPoint(original);

        Console.WriteLine($"Original : ({original.X}, {original.Y})");
        Console.WriteLine($"Rotated  : ({transformed.X:F2}, {transformed.Y:F2})");
    }
}
