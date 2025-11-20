using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (or create a new one)
        var document = new SVGDocument();
        var root = document.RootElement;

        // 2. Create a group element that we will transform
        var group = new SVGGroupElement(document);
        root.AppendChild(group);

        // 3. Create a matrix and set the M12 (first‑row, second‑column) value
        IMatrix matrix = new Matrix();          // Matrix implements IMatrix
        matrix.M12 = 0.5f;                       // horizontal shear factor

        // 4. Apply the matrix to the group via the Transform attribute
        group.SetAttribute("transform", $"matrix({matrix.M11} {matrix.M12} {matrix.M21} {matrix.M22} {matrix.M31} {matrix.M32})");

        // 5. (Optional) Add a simple shape so we can see the effect
        var rect = new SVGRectElement(document)
        {
            X = 10, Y = 10, Width = 80, Height = 40,
            Fill = new SVGPaint("red")
        };
        group.AppendChild(rect);

        // 6. Save the SVG
        document.Save("Sheared.svg");
        Console.WriteLine("SVG saved – check Sheared.svg");
    }
}
