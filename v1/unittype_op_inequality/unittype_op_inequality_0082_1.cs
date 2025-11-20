using System;
using Aspose.Svg.Drawing;   // UnitType lives in this namespace

class Program
{
    static void Main()
    {
        // Create two UnitType values – one via the predefined field,
        // the other via the implicit string conversion.
        UnitType u1 = UnitType.Ch;          // "ch" unit (relative to the width of the “0”)
        UnitType u2 = "px";                 // implicit conversion from string to UnitType

        // Use the inequality operator (op_Inequality) to compare them.
        bool areDifferent = u1 != u2;

        Console.WriteLine($"u1 = {u1}, u2 = {u2}");
        Console.WriteLine($"Are the two UnitType values different? {areDifferent}");
    }
}
