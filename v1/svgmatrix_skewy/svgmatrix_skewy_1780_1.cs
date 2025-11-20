using System;
using Aspose.Svg.DataTypes;   // SVGMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Start with the identity matrix (a=1, b=0, c=0, d=1, e=0, f=0)
        SVGMatrix identity = new SVGMatrix
        {
            A = 1, B = 0,
            C = 0, D = 1,
            E = 0, F = 0
        };

        // 2. Apply a skewY of 30 degrees
        float angleDeg = 30f;
        SVGMatrix skewed = identity.SkewY(angleDeg);

        // 3. Show the resulting matrix components
        Console.WriteLine("Original matrix : " + identity);
        Console.WriteLine($"SkewY({angleDeg}°) matrix : " + skewed);
        // The ToString() output is in the form "a c e  b d f"
    }
}
