using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.DataTypes;   // SVGMatrix implements IMatrix

class Program
{
    static void Main()
    {
        // 1. Create a matrix – translate (20,10) then scale by 2.
        SVGMatrix matrix = new SVGMatrix();
        matrix.Translate(20f, 10f);
        matrix.Scale(2f);               // uniform scale

        // 2. Points to be transformed.
        PointF[] pts = new PointF[]
        {
            new PointF(0, 0),
            new PointF(5, 5),
            new PointF(-3, 4)
        };

        // 3. Apply the matrix to the whole array.
        matrix.TransformPoints(pts);    // IMatrix.TransformPoints

        // 4. Show the transformed coordinates.
        for (int i = 0; i < pts.Length; i++)
            Console.WriteLine($"Point {i}: {pts[i].X:F2}, {pts[i].Y:F2}");
    }
}
