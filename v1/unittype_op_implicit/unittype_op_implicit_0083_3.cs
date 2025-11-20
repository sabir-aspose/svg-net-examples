using System;
using Aspose.Svg.Drawing;   // UnitType lives in this namespace

class Program
{
    static void Main()
    {
        // Implicitly convert a string that represents a CSS unit
        UnitType unitFromString = "px";   // calls UnitType.op_Implicit

        // The resulting UnitType can be inspected or passed to other Aspose.SVG APIs
        Console.WriteLine($"Converted UnitType: {unitFromString}");

        // Example of using the UnitType with a Unit object (if you need it later)
        // var length = new Unit(15, unitFromString);   // not shown in docs, just illustrative
    }
}
