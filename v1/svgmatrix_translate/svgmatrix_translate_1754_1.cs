using System;
using Aspose.Svg.DataTypes;   // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // 1. Start with the identity matrix (a=1, d=1, others = 0)
        SVGMatrix identity = new SVGMatrix
        {
            A = 1, B = 0,
            C = 0, D = 1,
            E = 0, F = 0
        };

        Console.WriteLine("Identity matrix : " + identity.ToString());

        // 2. Apply a translation of (50, 30) units
        SVGMatrix translated = identity.Translate(50f, 30f);

        // 3. Show the resulting matrix
        Console.WriteLine("After Translate(50,30) : " + translated.ToString());

        // 4. You can chain further transformations, e.g. scale after translate
        SVGMatrix scaled = translated.Scale(2f);   // uniform scale by 2
        Console.WriteLine("After Scale(2) : " + scaled.ToString());
    }
}
