using System;
using Aspose.Svg.Drawing;          // UnitType lives here

class Program
{
    static void Main()
    {
        // Choose a predefined UnitType value (e.g., Auto)
        UnitType unit = UnitType.Auto;

        // Explicitly convert the UnitType to a string
        string unitAsString = (string)unit;

        // Show the result
        Console.WriteLine($"UnitType value: {unit}");
        Console.WriteLine($"Converted to string: \"{unitAsString}\"");
    }
}
