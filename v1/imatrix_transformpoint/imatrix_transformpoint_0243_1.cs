using System;
using System.Drawing;                     // PointF
using Aspose.Svg;                         // IMatrix
using Aspose.Svg.DataTypes;               // SVGMatrix (concrete implementation)

class TransformPointDemo
{
    static void Main()
    {
        // 1. Create an identity matrix
        IMatrix matrix = new SVGMatrix();

        // 2. Add a translation of (30, 15) to the matrix
        //    (SVGMatrix.Translate returns a new matrix, so we assign it back)
        matrix = ((SVGMatrix)matrix).Translate(30f, 15f);

        // 3. Point before transformation
        PointF original = new PointF(10f, 5f);
        Console.WriteLine($"Original point: {original}");

        // 4. Transform the point using the matrix
        PointF transformed = matrix.TransformPoint(original);
        Console.WriteLine($"Transformed point: {transformed}");
    }
}
