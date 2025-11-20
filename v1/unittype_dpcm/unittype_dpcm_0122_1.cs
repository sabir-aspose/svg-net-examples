using System;
using Aspose.Svg.Drawing;          // Unit, UnitType, LengthOrAuto live here

class Program
{
    static void Main()
    {
        // Create a length of 12 dots‑per‑centimeter.
        // The Unit constructor that takes (value, UnitType) exists in Aspose.SVG.
        Unit length = new Unit(12, UnitType.Dpcm);

        // Show the numeric value and the unit type.
        Console.WriteLine($"Value : {length.Value}");
        Console.WriteLine($"Unit  : {length.UnitType}");   // prints "Dpcm"

        // The same unit can be used with LengthOrAuto if needed.
        LengthOrAuto loa = new LengthOrAuto(5, UnitType.Dpcm);
        Console.WriteLine($"LengthOrAuto unit: {loa.UnitType}");
    }
}
