using System;
using Aspose.Svg.Drawing;   // contains Unit and Length

class Program
{
    static void Main()
    {
        // 15 mm expressed as a Length object
        Length fifteenMm = Unit.FromMillimeters(15.0);

        // Show the internal representation (value + unit)
        Console.WriteLine($"Length = {fifteenMm}");   // prints "15mm"

        // The Length can be passed to any Aspose.SVG API that accepts a Length.
        // Example (hypothetical): setting the width of an SVG document.
        // var doc = new SvgDocument();
        // doc.Width = fifteenMm;
    }
}
