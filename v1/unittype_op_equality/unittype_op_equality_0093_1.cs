using System;
using Aspose.Svg.Drawing;   // UnitType lives here

class Program
{
    static void Main()
    {
        // Implicit conversion from string to UnitType
        UnitType unitA = "px";      // pixels
        UnitType unitB = "px";      // another pixels instance
        UnitType unitC = "em";      // different unit

        // Equality check – uses UnitType.op_Equality
        bool aEqualsB = unitA == unitB;   // true
        bool aEqualsC = unitA == unitC;   // false

        Console.WriteLine($"unitA == unitB : {aEqualsB}");
        Console.WriteLine($"unitA == unitC : {aEqualsC}");
    }
}
