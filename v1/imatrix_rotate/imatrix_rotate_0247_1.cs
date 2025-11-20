using System;
using System.Drawing;                     // PointF
using Aspose.Svg.Drawing;                 // IMatrix, Matrix, WebMatrixOrder

class Program
{
    static void Main()
    {
        // 1. Create a matrix (identity matrix)
        IMatrix matrix = new Matrix();   // Matrix implements IMatrix

        // 2. Rotate the matrix 45 degrees (default order = Append)
        matrix.Rotate(45f);

        // 3. Rotate another 30 degrees, but prepend the rotation
        matrix.Rotate(30f, WebMatrixOrder.Prepend);

        // 4. Transform a point (10,0) using the combined matrix
        PointF original = new PointF(10f, 0f);
        PointF transformed = matrix.TransformPoint(original);

        // 5. Show the result
        Console.WriteLine($"Original point : ({original.X}, {original.Y})");
        Console.WriteLine($"Transformed point: ({transformed.X:F2}, {transformed.Y:F2})");
    }
}
