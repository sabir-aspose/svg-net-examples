using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGAngle lives here

class Program
{
    static void Main()
    {
        // Create a fresh SVG document
        var doc = new SvgDocument();

        // Create an <svg> root element (required for a valid document)
        var root = doc.CreateElement("svg");
        doc.AppendChild(root);

        // Create an SVGAngle instance and set its value in degrees
        var angle = new SVGAngle();          // public constructor is available
        angle.Value = 30.0f;                 // 30 degrees

        // The other members are updated automatically
        Console.WriteLine($"Degrees : {angle.Value}");
        Console.WriteLine($"String  : {angle.ValueAsString}");   // "30deg"
        Console.WriteLine($"Unit    : {angle.UnitType}");        // SVG_ANGLETYPE_DEG

        // Change the angle using the string representation
        angle.ValueAsString = "1.5rad";      // parses the string and updates Value
        Console.WriteLine($"New degrees : {angle.Value}");     // ≈86.1946
    }
}
