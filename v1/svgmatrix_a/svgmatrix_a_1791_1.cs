using System;
using Aspose.Svg;                 // core Aspose.SVG namespace
using Aspose.Svg.DataTypes;      // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // 1. Create a new matrix (defaults to the identity matrix)
        SVGMatrix matrix = new SVGMatrix();

        // 2. Show the default values
        Console.WriteLine("Default matrix : " + matrix.ToString());

        // 3. Change the A component – e.g. scale X‑axis by 2.5
        matrix.A = 2.5f;               // horizontal scale factor

        // 4. Inspect the matrix after the change
        Console.WriteLine("After setting A = 2.5 : " + matrix.ToString());

        // (Optional) Use the matrix as a transform on an SVG element
        // var svgDoc = new SVGDocument("input.svg");
        // var rect   = svgDoc.RootElement.GetElementsByTagName("rect")[0];
        // rect.Transform = matrix;   // now the rectangle is stretched horizontally
    }
}
