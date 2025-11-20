using System;
using Aspose.Svg.Drawing;          // IMatrix and WebMatrixOrder live here

class Program
{
    static void Main()
    {
        // 1. Create an empty matrix (identity)
        IMatrix matrix = new Matrix();

        // 2. Append a translation (move 50,30) then a scale (2×,2×)
        matrix.Translate(50, 30, WebMatrixOrder.Append);
        matrix.Scale(2, 2, WebMatrixOrder.Append);
        Console.WriteLine("After Append order:  " + matrix);

        // 3. Reset to identity
        matrix.Reset();

        // 4. Prepend a translation then a scale (order reversed)
        matrix.Translate(50, 30, WebMatrixOrder.Prepend);
        matrix.Scale(2, 2, WebMatrixOrder.Prepend);
        Console.WriteLine("After Prepend order: " + matrix);
    }
}
