using System;
using Aspose.Svg.Drawing;   // contains Unit, UnitType, Length, etc.

class Program
{
    static void Main()
    {
        // Create a Length value of 5 centimeters.
        Length length = Unit.FromCentimeters(5);

        // Show the value and its unit type.
        Console.WriteLine($"Length value : {length}");
        Console.WriteLine($"Unit type    : {length.UnitType}");

        // Create an Angle of 45 degrees.
        Angle angle = Unit.FromDegrees(45);
        Console.WriteLine($"Angle value  : {angle}");
        Console.WriteLine($"Unit type    : {angle.UnitType}");
    }
}
