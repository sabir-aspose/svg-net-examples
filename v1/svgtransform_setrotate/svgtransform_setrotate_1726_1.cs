using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.DataTypes;      // SVGTransform, SVGMatrix, etc.

class Program
{
    static void Main()
    {
        // 1. Create a new SVGTransform instance (default – identity matrix)
        SVGTransform rotateTransform = new SVGTransform();

        // 2. Define a rotation:
        //    – 30 degrees
        //    – centre of rotation at (150, 80) user units
        rotateTransform.SetRotate(30f, 150f, 80f);

        // 3. The transform now represents "rotate(30 150 80)".
        //    You can inspect its string representation or matrix.
        Console.WriteLine("Transform string: " + rotateTransform.ToString());

        // 4. (Optional) Get the underlying matrix if you need the numeric values
        SVGMatrix m = rotateTransform.Matrix;
        Console.WriteLine($"Matrix: [{m.A}, {m.B}, {m.C}, {m.D}, {m.E}, {m.F}]");
    }
}
