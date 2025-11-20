using System;
using Aspose.Svg;                 // SVG document classes
using Aspose.Svg.Drawing;        // IMatrix interface
using Aspose.Svg.Rendering;      // GraphicContext (provides a matrix)

class Program
{
    static void Main()
    {
        // Create an empty SVG document (no file needed for the demo)
        var svgDoc = new SvgDocument();

        // GraphicContext gives us a transformation matrix (initially identity)
        var gc = new GraphicContext(svgDoc);
        IMatrix original = gc.TransformationMatrix;

        // Change the original matrix – e.g., translate by (50,30)
        original.M31 = 50;   // X‑translation
        original.M32 = 30;   // Y‑translation

        // Clone the matrix – the clone now holds the same values
        IMatrix clone = original.Clone();

        // Modify the original matrix again to prove the clone is independent
        original.M31 = 100;

        // Output the values
        Console.WriteLine($"Clone   -> M31 = {clone.M31}, M32 = {clone.M32}");
        Console.WriteLine($"Original-> M31 = {original.M31}, M32 = {original.M32}");
    }
}
