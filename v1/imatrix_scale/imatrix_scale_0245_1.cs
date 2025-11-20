using System;
using System.Drawing;
using Aspose.Svg.Drawing;          // IMatrix, WebMatrixOrder
using Aspose.Svg;                  // (optional, for loading/saving SVG)

class Program
{
    static void Main()
    {
        // 1. Create a concrete matrix (the concrete type implements IMatrix)
        IMatrix matrix = new Matrix();   // Matrix implements IMatrix

        // 2. Scale 2× on X and 0.5× on Y – order does not matter for a single operation
        matrix.Scale(2.0f, 0.5f);         // uniform overload
        // or: matrix.Scale(2.0f, 0.5f, WebMatrixOrder.Append);

        // 3. Show the resulting matrix values
        Console.WriteLine($"M11={matrix.M11}, M12={matrix.M12}");
        Console.WriteLine($"M21={matrix.M21}, M22={matrix.M22}");
        Console.WriteLine($"M31={matrix.M31}, M32={matrix.M32}");

        // 4. Transform a point to see the effect
        PointF original = new PointF(10, 20);
        PointF transformed = matrix.TransformPoint(original);
        Console.WriteLine($"Original point: {original}");
        Console.WriteLine($"Transformed point: {transformed}");
    }
}
