using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGPoint, SVGMatrix

class Program
{
    static void Main()
    {
        // 1. Create a point at (10, 20)
        SVGPoint pt = new SVGPoint { X = 10f, Y = 20f };
        Console.WriteLine($"Original point: {pt}");

        // 2. Build a transformation matrix.
        //    Here we combine a translation (dx = 30, dy = 40)
        //    and a scaling (sx = 2, sy = 2) for demonstration.
        SVGMatrix matrix = new SVGMatrix();          // identity matrix
        matrix = matrix.Translate(30f, 40f);         // translate
        matrix = matrix.Scale(2f, 2f);               // scale (Scale method exists in SVGMatrix)

        // 3. Apply the matrix to the point
        SVGPoint transformed = pt.MatrixTransform(matrix);

        // 4. Show the result
        Console.WriteLine($"Transformed point: {transformed}");
    }
}
