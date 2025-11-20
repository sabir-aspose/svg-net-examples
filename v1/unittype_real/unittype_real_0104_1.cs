using System;
using Aspose.Svg.Drawing;   // contains Unit, Length, UnitType

class Program
{
    static void Main()
    {
        // Create a length of 12.7 cm – the value is a double, so its UnitType is Real
        Length length = Unit.FromCentimeters(12.7);

        // Inspect the unit type
        UnitType type = length.UnitType;

        // Write the result – it will be "Real"
        Console.WriteLine($"Length value: {length.Value} cm");
        Console.WriteLine($"Unit type: {type}");          // prints "Real"
        Console.WriteLine($"Is it the predefined Real? {type == UnitType.Real}");
    }
}
