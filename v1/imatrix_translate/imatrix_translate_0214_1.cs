using System;
using System.Drawing;                 // PointF, RectangleF
using Aspose.Svg.Drawing;            // IMatrix, Matrix, WebMatrixOrder

class Program
{
    static void Main()
    {
        // 1. Create an identity matrix (the concrete type is Matrix)
        IMatrix matrix = new Matrix();   // identity by default

        // 2. Translate the matrix 30 units right and 15 units down
        matrix.Translate(30f, 15f);      // simple overload

        // 3. Use the matrix to move a point
        PointF original = new PointF(5f, 5f);
        PointF transformed = matrix.TransformPoint(original);

        // 4. Show the result
        Console.WriteLine($"Original point : ({original.X}, {original.Y})");
        Console.WriteLine($"Translated point: ({transformed.X}, {transformed.Y})");
    }
}
