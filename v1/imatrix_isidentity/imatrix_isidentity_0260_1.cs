using System;
using Aspose.Svg.Drawing;   // IMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create a matrix – the default constructor creates an identity matrix.
        IMatrix matrix = new Matrix();   // identity matrix: [1 0 0; 0 1 0; 0 0 1]

        // 2. Check whether it is the identity matrix.
        bool isIdentity = matrix.IsIdentity;
        Console.WriteLine($"Matrix is identity: {isIdentity}");   // True

        // 3. Modify the matrix (scale by 2 on the X axis).
        matrix.M11 = 2.0f;   // change element (1,1) from 1 → 2

        // 4. Re‑check the property.
        isIdentity = matrix.IsIdentity;
        Console.WriteLine($"After modification, matrix is identity: {isIdentity}"); // False
    }
}
