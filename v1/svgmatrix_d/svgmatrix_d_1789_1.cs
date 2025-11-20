using System;
using Aspose.Svg.DataTypes;   // SVGMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create an identity matrix (a = d = 1, the rest = 0)
        SVGMatrix matrix = new SVGMatrix
        {
            A = 1f,  // horizontal scale
            D = 1f   // vertical scale (default = 1)
        };

        Console.WriteLine("Initial matrix : " + matrix.ToString());

        // 2. Change the D component – e.g., double the height of objects
        matrix.D = 2.0f;   // vertical scaling factor = 2

        // 3. Apply an additional translation (just to show chaining)
        matrix = matrix.Translate(30f, 50f);

        Console.WriteLine("After setting D = 2 and translating (30,50):");
        Console.WriteLine(matrix.ToString());
    }
}
