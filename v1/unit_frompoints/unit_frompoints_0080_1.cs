using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;          // Unit, Length

class Program
{
    static void Main()
    {
        // Create a Length of 72 points (1 inch)
        Length oneInch = Unit.FromPoints(72.0);

        // Show the value and its unit
        Console.WriteLine($"Length: {oneInch}");   // → "72pt"

        // Use the Length when building a simple SVG document
        var doc = new SvgDocument();

        // Set the root <svg> size using the Length we created
        doc.Width  = oneInch;   // 72pt wide
        doc.Height = oneInch;   // 72pt high

        // Save the SVG (optional)
        doc.Save("square.svg");
        Console.WriteLine("SVG saved as square.svg");
    }
}
