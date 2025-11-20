using System;
using Aspose.Svg.Drawing;   // IMatrix lives in this namespace

class Program
{
    static void Main()
    {
        // -------------------------------------------------
        // 1. Obtain an IMatrix instance.
        //    In a real scenario you would get it from an
        //    SVG element’s Transform property, e.g.:
        //        IMatrix matrix = svgElement.Transform.Matrix;
        //    For this demo we assume the variable already exists.
        // -------------------------------------------------
        IMatrix matrix = GetSampleMatrix();   // placeholder – replace with real matrix

        // 2. Retrieve the raw elements of the matrix.
        float[] elements = matrix.GetElements();

        // 3. Show the values.
        Console.WriteLine("Matrix elements: " + string.Join(", ", elements));
    }

    // -----------------------------------------------------------------
    // Helper that creates a simple matrix for demonstration purposes.
    // In actual code you would not need this – you would already have
    // an IMatrix coming from the SVG DOM.
    // -----------------------------------------------------------------
    private static IMatrix GetSampleMatrix()
    {
        // Aspose.SVG provides a concrete implementation of IMatrix
        // (e.g., Matrix) that can be instantiated directly.
        // The concrete class name is not shown in the docs, but any
        // class that implements IMatrix works the same way.
        var m = new Aspose.Svg.Drawing.Matrix();   // concrete matrix
        m.M11 = 1;  // scale‑X
        m.M12 = 0;
        m.M21 = 0;
        m.M22 = 1;  // scale‑Y
        m.M31 = 50; // translate‑X
        m.M32 = 100; // translate‑Y
        return m;
    }
}
