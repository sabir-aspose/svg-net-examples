using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SVGDocument("sample.svg");

        // Get the first element that has a transform (for demo we just take the root)
        ITransformable transformable = doc.Root as ITransformable;
        if (transformable == null) return;

        // Obtain the current matrix (creates an identity matrix if none exists)
        IMatrix matrix = transformable.Transform.Matrix;

        // Show the original state
        Console.WriteLine($"IsIdentity : {matrix.IsIdentity}");
        Console.WriteLine($"IsInvertible: {matrix.IsInvertible}");

        // Apply a simple translation (tx = 50, ty = 30)
        matrix.M31 = 50;   // translation X
        matrix.M32 = 30;   // translation Y

        // Clone the matrix for later use
        IMatrix cloned = matrix.Clone();

        // Write the raw elements
        float[] elems = cloned.GetElements();
        Console.WriteLine("Matrix elements: " + string.Join(", ", elems));

        // Assign the modified matrix back to the element
        transformable.Transform.Matrix = matrix;

        // Save the changed SVG
        doc.Save("sample_translated.svg");
    }
}
