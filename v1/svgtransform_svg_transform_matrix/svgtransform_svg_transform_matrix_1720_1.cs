using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (only needed to get a factory object)
        var doc = new SVGDocument();

        // 2. Build a matrix: start with identity, then translate (30, 50) and scale (2, 2)
        SVGMatrix matrix = doc.CreateSVGMatrix();          // identity matrix
        matrix = matrix.Translate(30f, 50f);               // e = 30, f = 50
        matrix = matrix.Scale(2f, 2f);                     // a = 2, d = 2

        // 3. Create an SVGTransform that is explicitly a matrix transform
        SVGTransform matrixTransform = doc.CreateSVGTransformFromMatrix(matrix);

        // 4. Verify that the type is SVG_TRANSFORM_MATRIX
        System.Console.WriteLine(
            $"Transform type: {matrixTransform.Type} " +
            $"(expected {SVGTransform.SVG_TRANSFORM_MATRIX})");

        // 5. Print the matrix values (a‑f) – they are live, so changes reflect instantly
        System.Console.WriteLine("Matrix: " + matrixTransform.Matrix.ToString());

        // 6. (Optional) Apply the transform to an element, e.g. a rectangle
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.Transform = matrixTransform;   // assign the matrix transform
        doc.RootElement.AppendChild(rect);
    }
}
