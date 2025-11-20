using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGMatrix, SVGTransform, etc.

class Program
{
    static void Main()
    {
        // 1. Obtain an SVGSVGElement – normally this comes from a loaded document.
        //    For the purpose of the demo we instantiate one directly.
        SVGSVGElement svgRoot = new SVGSVGElement();

        // 2. Build the matrix you want the transform to represent.
        //    Here we create a simple translation of (30, 50).
        SVGMatrix matrix = new SVGMatrix();
        matrix.Translate(30, 50);          // matrix now holds the translation values

        // 3. Create a transform that is initialized with the matrix.
        SVGTransform transform = svgRoot.CreateSVGTransformFromMatrix(matrix);

        // 4. Use the transform – e.g., inspect its type and matrix.
        Console.WriteLine($"Transform type: {transform.Type}");   // SVG_TRANSFORM_MATRIX
        Console.WriteLine($"Matrix values: {transform.Matrix}"); // prints "matrix(1 0 0 1 30 50)"
    }
}
