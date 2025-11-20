using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // 1. Start with an identity matrix (no transformation)
        SVGMatrix matrix = new SVGMatrix();

        // 2. Rotate the matrix 45° clockwise
        SVGMatrix rotated = matrix.Rotate(45f);

        // 3. Show the resulting matrix values (a, b, c, d, e, f)
        Console.WriteLine("Original matrix : " + matrix);
        Console.WriteLine("Rotated matrix  : " + rotated);
        // The output is something like:
        // a=0.7071 b=0.7071 c=-0.7071 d=0.7071 e=0 f=0
    }
}
