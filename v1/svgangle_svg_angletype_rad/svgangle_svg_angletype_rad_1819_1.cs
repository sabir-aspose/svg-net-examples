using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGAngle lives here

class Program
{
    static void Main()
    {
        // Create a new SVGAngle object (the class can be instantiated directly)
        SVGAngle angle = new SVGAngle();

        // Set the angle using a string that includes the unit "rad"
        // This automatically updates Value, ValueInSpecifiedUnits and UnitType
        angle.ValueAsString = "1.5708rad";   // ≈ 90° in radians

        // Read the stored value in degrees (the Value property is always in degrees)
        Console.WriteLine($"Value in degrees : {angle.Value}");   // 90

        // Read the value in the units we specified (radians)
        Console.WriteLine($"Value in radians : {angle.ValueInSpecifiedUnits}");

        // Check the unit type – it should be SVG_ANGLETYPE_RAD
        if (angle.UnitType == SVGAngle.SVG_ANGLETYPE_RAD)
        {
            Console.WriteLine("The angle unit is radians (SVG_ANGLETYPE_RAD).");
        }
        else
        {
            Console.WriteLine("The angle unit is NOT radians.");
        }

        // The ToString() method shows the angle as it would appear in SVG markup
        Console.WriteLine($"SVG representation : {angle}");
    }
}
