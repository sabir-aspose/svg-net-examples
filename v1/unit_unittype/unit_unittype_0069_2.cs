using System;
using Aspose.Svg.Drawing;   // contains Unit, UnitType, Length, etc.

class Program
{
    static void Main()
    {
        // Create a length of 12 centimeters.
        Length length = Unit.FromCentimeters(12);

        // Retrieve the unit type of the Length instance.
        UnitType type = length.UnitType;

        // Show the type (explicit conversion to string is supported).
        Console.WriteLine($"Length value: {length.Value} cm");
        Console.WriteLine($"Unit type: {(string)type}");   // prints "Real"
    }
}
