using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;

class TransformMatrixDemo
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find an element that has a transform (e.g., the first <g>)
        var g = (SVGGraphicsElement)doc.GetElementsByTagName("g")[0];

        // 3. Obtain its first SVGTransform (assume it exists)
        var transform = g.Transform.BaseVal[0];          // SVGTransform
        Console.WriteLine($"Original type: {transform.Type}");

        // 4. Work with the live matrix
        SVGMatrix matrix = transform.Matrix;             // live SVGMatrix
        matrix = matrix.Translate(50f, 30f);             // post‑multiply translation
        transform.SetMatrix(matrix);                     // set the new matrix (type becomes MATRIX)

        // 5. Save the result
        doc.Save("output.svg");
    }
}
