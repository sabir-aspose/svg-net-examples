using System;
using Aspose.Svg.Drawing;   // UnitType lives in this namespace

class Program
{
    static void Main()
    {
        // Choose a predefined unit – here we use the real‑number unit.
        UnitType unit = UnitType.Real;

        // Explicitly convert the UnitType to its string representation.
        string unitName = (string)unit;   // calls UnitType.op_Explicit

        // Show the result.
        Console.WriteLine($"The selected unit is: {unitName}");
        // Output: The selected unit is: Real
    }
}
