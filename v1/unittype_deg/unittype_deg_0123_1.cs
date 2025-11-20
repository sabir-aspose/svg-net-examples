using System;
using Aspose.Svg.Drawing;   // Unit & UnitType live here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a Unit that represents 45 degrees.
        //    (The Unit constructor that takes a value and a UnitType exists in Aspose.SVG.)
        Unit angle = new Unit(45, UnitType.Deg);

        // 2️⃣ Read back the unit type – it will be Deg.
        Console.WriteLine($"Angle value: {angle.Value} {angle.UnitType}");

        // 3️⃣ Convert the UnitType to its string representation (explicit cast).
        string degString = (string)UnitType.Deg;
        Console.WriteLine($"UnitType.Deg as string: \"{degString}\"");

        // 4️⃣ Implicit conversion from string to UnitType (the opposite direction).
        UnitType fromString = "deg";   // works because of the implicit operator
        Console.WriteLine($"Parsed UnitType: {fromString}");
    }
}
