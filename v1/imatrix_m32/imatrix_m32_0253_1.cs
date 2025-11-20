using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var svgDoc = new SVGDocument("input.svg");

        // 2. Create a matrix – the concrete type implements IMatrix
        IMatrix matrix = new Matrix();   // Matrix is the concrete implementation in Aspose.SVG

        // 3. Set the vertical translation (third row, second column)
        matrix.M32 = 50f;   // moves everything 50 units down

        // 4. Apply the matrix to a group element (or any drawable element)
        var group = svgDoc.RootElement.AppendChild(new GroupElement());
        group.Transform = matrix;   // the group now inherits the translation

        // 5. Save the modified SVG
        svgDoc.Save("output.svg");

        Console.WriteLine("M32 set to {0} – SVG saved as output.svg", matrix.M32);
    }
}
