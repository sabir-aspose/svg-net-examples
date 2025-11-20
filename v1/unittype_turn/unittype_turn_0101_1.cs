using System;
using Aspose.Svg.Drawing;   // Unit, UnitType, Angle are defined here

class Program
{
    static void Main()
    {
        // 1. The predefined UnitType for “turn”
        UnitType turnType = UnitType.Turn;
        Console.WriteLine($"UnitType value: {turnType}");   // → turn

        // 2. Create an Angle expressed in turns (e.g., 0.25 turn = 90°)
        Angle quarterTurn = Unit.FromTurns(0.25);
        Console.WriteLine($"Angle value: {quarterTurn.Value} {quarterTurn.UnitType}");

        // 3. Implicit conversion from string works as well
        UnitType alsoTurn = "turn";
        Console.WriteLine($"Implicit conversion yields same: {alsoTurn == turnType}");
    }
}
