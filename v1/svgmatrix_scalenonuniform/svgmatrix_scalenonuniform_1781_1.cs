using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;          // SVGMatrix, SVGTransform, etc.

class Program
{
    static void Main()
    {
        // 1. Create an identity matrix (the default constructor gives the identity matrix)
        SVGMatrix matrix = new SVGMatrix();

        // 2. Apply a translation first (just to show that the scaling is *post‑multiplied*)
        matrix = matrix.Translate(50f, 30f);   // move the object to (50,30)

        // 3. Apply a non‑uniform scale: 2× on X, 0.5× on Y
        SVGMatrix scaled = matrix.ScaleNonUniform(2.0f, 0.5f);

        // 4. Attach the resulting matrix to a transform object
        SVGTransform transform = new SVGTransform();
        transform.SetScale(1f, 1f);            // initialise as a scale transform
        transform.Matrix = scaled;             // replace its matrix with the combined one

        // 5. Print the matrix values (a, b, c, d, e, f) – useful for debugging
        Console.WriteLine("Resulting matrix:");
        Console.WriteLine(scaled.ToString()); // e.g. "a=2 b=0 c=0 d=0.5 e=50 f=30"
    }
}
