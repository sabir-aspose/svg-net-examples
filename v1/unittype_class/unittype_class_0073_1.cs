using System;
using Aspose.Svg.Drawing;   // contains Unit, Length, UnitType

class Program
{
    static void Main()
    {
        // Create a Length value expressed in centimeters
        Length length = Unit.FromCentimeters(12.5);

        // Retrieve its UnitType (should be Real because centimeters are a real number)
        UnitType type = length.UnitType;

        // Print the unit type name
        Console.WriteLine($"Length value: {length.Value} cm");
        Console.WriteLine($"Unit type: {(string)type}");   // explicit conversion to string
    }
}
