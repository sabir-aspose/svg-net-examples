using System;
using System.Drawing;                 // RectangleF
using Aspose.Svg.Drawing;            // IMatrix
using Aspose.Svg.Rendering;          // GraphicContext

class Program
{
    static void Main()
    {
        // 1️⃣ Get a matrix (the GraphicContext supplies an identity matrix by default)
        GraphicContext gc = new GraphicContext();
        IMatrix matrix = gc.TransformationMatrix;

        // 2️⃣ Apply a simple translation by setting the matrix’s offset values
        matrix.M31 = 50;   // translate X by 50
        matrix.M32 = 30;   // translate Y by 30

        // 3️⃣ Rectangle before transformation
        RectangleF original = new RectangleF(0, 0, 120, 80);

        // 4️⃣ Transform the rectangle with the matrix
        RectangleF transformed = matrix.TransformRectangle(original);

        // 5️⃣ Show the result
        Console.WriteLine($"Original    : {original}");
        Console.WriteLine($"Transformed : {transformed}");
    }
}
