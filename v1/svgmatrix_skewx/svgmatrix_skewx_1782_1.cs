using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // 1. Start with an identity matrix (all components = default values)
        SVGMatrix matrix = new SVGMatrix
        {
            A = 1, B = 0,
            C = 0, D = 1,
            E = 0, F = 0
        };

        // 2. Apply a skew on the X‑axis – 30 degrees (angle is in degrees)
        float angleDeg = 30f;
        SVGMatrix skewed = matrix.SkewX(angleDeg);

        // 3. Show the resulting matrix components
        Console.WriteLine("Original matrix : " + matrix);
        Console.WriteLine($"SkewX({angleDeg}°) matrix : " + skewed);
    }
}
