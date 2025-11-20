using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (any SVG will do)
        var doc = new SvgDocument("input.svg");

        // Get the first graphical element (for demo purposes)
        var element = doc.RootElement.FirstChild;

        // Obtain its current transformation matrix (creates an identity matrix if none)
        IMatrix matrix = element.Transform?.Matrix ?? new Matrix();

        // ---- use M31 -------------------------------------------------
        // Move the element 50 units to the right
        matrix.M31 = 50f;   // horizontal translation (dx)

        // (optional) also set vertical translation via M32
        matrix.M32 = 20f;   // vertical translation (dy)

        // Apply the modified matrix back to the element
        element.Transform = new SvgTransform(matrix);

        // Save the result so you can see the translation effect
        doc.Save("output.svg");

        Console.WriteLine($"M31 (dx) set to {matrix.M31}, M32 (dy) set to {matrix.M32}");
    }
}
