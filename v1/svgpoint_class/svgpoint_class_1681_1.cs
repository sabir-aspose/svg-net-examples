using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.DataTypes;      // SVGPoint, SVGMatrix, etc.

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVGPoint (initially 0,0) – no document needed.
        using (SVGPoint pt = new SVGSVGElement().CreateSVGPoint())
        {
            // 2. Set coordinates.
            pt.X = 120.5f;
            pt.Y = 80.0f;

            // 3. Show the point.
            Console.WriteLine($"Original point: {pt}");   // uses ToString()

            // 4. (Optional) Apply a simple translation matrix.
            //    Here we build a matrix that moves the point by (+30, +15).
            SVGMatrix translate = new SVGMatrix
            {
                // 2×3 matrix layout:
                // [ a c e ]
                // [ b d f ]
                // For a pure translation: a = d = 1, e = tx, f = ty
                A = 1, D = 1, E = 30, F = 15
            };

            SVGPoint transformed = pt.MatrixTransform(translate);
            Console.WriteLine($"Translated point: {transformed}");

            // 5. Clean up the transformed point (Dispose is also called by using‑block).
            transformed.Dispose();
        }
    }
}
