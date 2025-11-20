using System;
using Aspose.Svg.Drawing;   // contains Unit and UnitType

class Program
{
    static void Main()
    {
        // Get the Dppx unit type
        UnitType dppx = UnitType.Dppx;

        // Show its string representation (explicit conversion is supported)
        string dppxString = (string)dppx;
        Console.WriteLine($"UnitType.Dppx as string: {dppxString}");

        // Create a Unit that uses the Dppx type (value = 2.5 dppx)
        Unit length = new Unit(2.5, dppx);

        // Output the value and its unit type
        Console.WriteLine($"Length value: {length.Value}");
        Console.WriteLine($"Length unit type: {length.UnitType}");
    }
}
