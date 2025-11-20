using System;
using Aspose.Svg.Drawing;   // UnitType lives in this namespace

class Program
{
    static void Main()
    {
        // Pre‑defined unit values
        UnitType auto1 = UnitType.Auto;          // measurement not defined
        UnitType auto2 = "Auto";                  // implicit conversion from string

        // Equality using the strongly‑typed overload
        bool sameTyped = auto1.Equals(auto2);
        Console.WriteLine($"auto1.Equals(auto2)  -> {sameTyped}");

        // Equality using the object overload
        object chUnit = UnitType.Ch;              // another predefined unit
        bool sameObject = auto1.Equals(chUnit);
        Console.WriteLine($"auto1.Equals(chUnit) -> {sameObject}");

        // The == operator works the same way
        bool sameOperator = auto1 == auto2;
        Console.WriteLine($"auto1 == auto2       -> {sameOperator}");
    }
}
