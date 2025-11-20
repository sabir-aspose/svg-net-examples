using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;   // contains Unit and Length

class Program
{
    static void Main()
    {
        // Create a Length of 3.5 picas
        Length picaLength = Unit.FromPicas(3.5);

        // Show the internal value and its string representation
        Console.WriteLine($"Value: {picaLength.Value}");   // 3.5
        Console.WriteLine($"As string: {picaLength}");    // "3.5pc"

        // Use the Length when building a simple SVG document
        var doc = new SvgDocument();
        doc.Width = picaLength;      // set width = 3.5 picas
        doc.Height = Unit.FromPicas(2); // height = 2 picas

        // Save the SVG (optional)
        doc.Save("pica-example.svg");
    }
}
