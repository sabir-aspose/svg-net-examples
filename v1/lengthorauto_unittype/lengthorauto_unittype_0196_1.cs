using System;
using Aspose.Svg.Drawing;   // contains LengthOrAuto, Length, Unit, UnitType

class Program
{
    static void Main()
    {
        // 1️⃣ Create a Length expressed in millimetres
        Length mmLength = Unit.FromMillimeters(15.0);

        // 2️⃣ Wrap the Length in a LengthOrAuto instance (state = length)
        LengthOrAuto lo = new LengthOrAuto(mmLength);

        // 3️⃣ Query the unit type of the stored length
        UnitType type = lo.UnitType;               // <-- the property we are demonstrating
        Console.WriteLine($"LengthOrAuto holds a length of type: {type}");

        // 4️⃣ Show the same property for an “auto” container
        LengthOrAuto auto = new LengthOrAuto();    // state = auto
        Console.WriteLine($"Auto container reports unit type: {auto.UnitType}");
    }
}
