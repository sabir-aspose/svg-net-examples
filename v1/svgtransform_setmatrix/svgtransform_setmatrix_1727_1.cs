using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.DataTypes;           // SVGMatrix, SVGTransform, etc.

public class TransformDemo
{
    public void ApplyCustomMatrix()
    {
        // 1️⃣ Build the matrix you want to use.
        //    – Scale X by 2.0
        //    – Scale Y by 0.5
        //    – Translate by (30, 40)
        SVGMatrix matrix = new SVGMatrix();
        matrix.A = 2.0f;   // a – scale X
        matrix.D = 0.5f;   // d – scale Y
        matrix.E = 30.0f;  // e – translate X
        matrix.F = 40.0f;  // f – translate Y
        // b, c remain 0 (no skew/rotation)

        // 2️⃣ Obtain an SVGTransform instance.
        //    In a real scenario you get it from an element’s
        //    TransformList, e.g. element.Transforms[0].
        //    Here we create one directly for illustration.
        SVGTransform transform = new SVGTransform();

        // 3️⃣ Apply the matrix to the transform.
        transform.SetMatrix(matrix);

        // At this point:
        //   transform.Type == SVGTransform.Type.SVG_TRANSFORM_MATRIX
        //   and its internal matrix contains the values we set above.
    }
}
