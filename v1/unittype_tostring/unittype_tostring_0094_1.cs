using System;
using Aspose.Svg.Drawing;   // Unit and UnitType live here

class Program
{
    static void Main()
    {
        // Create a length of 2.5 centimeters.
        // (Unit.FromCentimeters is listed in the Unit class documentation.)
        Unit length = Unit.FromCentimeters(2.5);

        // Get the unit type of the created Unit.
        UnitType utype = length.UnitType;   // e.g. UnitType.Cm

        // Convert the UnitType to its string representation.
        string unitName = utype.ToString(); // "cm"

        Console.WriteLine($"Length: {length.Value} {unitName}");
        // Output: Length: 2.5 cm
    }
}
