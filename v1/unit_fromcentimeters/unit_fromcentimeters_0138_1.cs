using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Drawing;      // Unit, Length, UnitType

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svg = new SvgDocument();

        // Set the canvas size to 5 cm × 3 cm using Unit.FromCentimeters
        svg.Width  = Unit.FromCentimeters(5.0);   // 5 cm
        svg.Height = Unit.FromCentimeters(3.0);   // 3 cm

        // Add a simple rectangle so the file is not empty
        var rect = new Aspose.Svg.Shapes.SvgRect
        {
            X = Unit.FromCentimeters(0.5),
            Y = Unit.FromCentimeters(0.5),
            Width  = Unit.FromCentimeters(4.0),
            Height = Unit.FromCentimeters(2.0),
            Fill = new Aspose.Svg.SvgPaintServer("lightblue")
        };
        svg.RootElement.AppendChild(rect);

        // Save the SVG
        svg.Save("output.svg");
        Console.WriteLine("SVG saved – size expressed in centimetres.");
    }
}
