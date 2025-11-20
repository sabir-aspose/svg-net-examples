using System;
using Aspose.Svg.Drawing;   // Namespace that contains Unit and UnitType

class Program
{
    static void Main()
    {
        // 5 inches – the constructor signature (value, unit) is the typical one.
        // If the library uses a different overload, adjust accordingly.
        Unit length = new Unit(5.0, UnitType.In);

        // Access the UnitType of the created Unit
        UnitType type = length.UnitType;

        // Display the unit type (the implicit conversion to string works)
        Console.WriteLine($"Length = {length.Value} {type}");
        // Example output:  Length = 5 In
    }
}
