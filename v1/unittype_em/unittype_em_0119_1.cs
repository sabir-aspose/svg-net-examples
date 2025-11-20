using System;
using Aspose.Svg.Drawing;   // Unit & UnitType live here

class Program
{
    static void Main()
    {
        // 1️⃣ Get the predefined Em unit type
        UnitType emType = UnitType.Em;

        // 2️⃣ Convert it to a string (explicit operator)
        string emAsString = (string)emType;
        Console.WriteLine($"UnitType.Em as string: \"{emAsString}\"");

        // 3️⃣ Implicitly create a Unit that uses the Em type
        //    (the Unit constructor that accepts a value and a UnitType exists in the library)
        Unit fontSize = new Unit(1.5, emType);   // 1.5 em
        Console.WriteLine($"Font size = {fontSize.Value}{fontSize.UnitType}");

        // 4️⃣ You can also obtain the same UnitType from a string
        UnitType fromString = "em";   // implicit conversion string → UnitType
        Console.WriteLine($"Parsed from string: {fromString == UnitType.Em}");
    }
}
