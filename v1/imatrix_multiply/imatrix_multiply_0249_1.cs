using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;   // IMatrix lives here

class Program
{
    static void Main()
    {
        // Create two matrices (concrete implementation of IMatrix)
        IMatrix scale   = new Matrix();   // scale by 2
        scale.M11 = 2; scale.M22 = 2;     // diagonal = 2, rest = 0 (identity otherwise)

        IMatrix translate = new Matrix(); // translate by (30, 40)
        translate.M31 = 30; translate.M32 = 40;

        // Combine: first scale, then translate (post‑multiply translate)
        scale.Multiply(translate, WebMatrixOrder.Append);

        // Show the resulting matrix elements
        float[] elems = scale.GetElements();
        Console.WriteLine("Resulting matrix elements:");
        Console.WriteLine(string.Join(", ", elems));
    }
}
