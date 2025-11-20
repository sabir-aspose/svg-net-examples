using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // -------------------------------------------------
        // 1. Get a brush that implements ITransformableBrush.
        //    In real code you would obtain it from a drawing
        //    factory or from an existing SVG element.
        // -------------------------------------------------
        ITransformableBrush brush = GetTransformableBrush(); // placeholder

        // -------------------------------------------------
        // 2. Create a transformation matrix (e.g., scale 2× and rotate 45°).
        //    IMatrix is the type required by the interface.
        // -------------------------------------------------
        IMatrix matrix = CreateMatrix();          // placeholder
        matrix.Scale(2.0f, 2.0f);                  // enlarge 2×
        matrix.Rotate(45.0f);                      // rotate 45 degrees
        brush.TransformationMatrix = matrix;      // apply the matrix

        // -------------------------------------------------
        // 3. Choose how the brush repeats when the painted area
        //    is larger than the brush itself.
        // -------------------------------------------------
        brush.SpreadMode = SpreadMode.Repeat;     // tile the brush

        // -------------------------------------------------
        // 4. (Optional) Show that the brush is configured.
        // -------------------------------------------------
        Console.WriteLine("Brush transformation and spread mode set.");
    }

    // -----------------------------------------------------------------
    // Helper stubs – replace with real Aspose.SVG factory calls.
    // -----------------------------------------------------------------
    static ITransformableBrush GetTransformableBrush()
    {
        // Example: return a linear‑gradient brush created via a drawing factory.
        // The actual method name depends on the version of Aspose.SVG you use.
        throw new NotImplementedException("Replace with real brush creation.");
    }

    static IMatrix CreateMatrix()
    {
        // Example: return a matrix instance created via a drawing factory.
        throw new NotImplementedException("Replace with real matrix creation.");
    }
}
