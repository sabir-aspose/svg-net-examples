using System;
using Aspose.Svg.Drawing;   // contains Unit, Angle, UnitType

class Program
{
    static void Main()
    {
        // Create an Angle of half a turn (0.5 turn = 180 degrees)
        Angle halfTurn = Unit.FromTurns(0.5);

        // Show the internal representation
        Console.WriteLine("Angle created with Unit.FromTurns(0.5):");
        Console.WriteLine(halfTurn);               // calls Angle.ToString()
        // Example output: "180deg" (the exact format depends on the library)

        // If you need the numeric value in another unit, you can request it
        // (Angle derives from Unit, which supports GetValue(UnitType))
        double degrees = halfTurn.GetValue(UnitType.Degree);
        Console.WriteLine($"Value in degrees: {degrees}");
    }
}
