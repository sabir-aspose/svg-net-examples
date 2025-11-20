using System;
using Aspose.Svg.Drawing;   // contains Unit, UnitType, Length

class Program
{
    static void Main()
    {
        // Create a Length of 15 mm.
        Length sizeInMm = Unit.FromMillimeters(15);

        // The Length is internally marked with UnitType.Mm.
        // You can see the value and the unit by calling ToString().
        Console.WriteLine($"Length: {sizeInMm}");   // e.g. "15mm"

        // If you need the raw UnitType, you can compare it:
        bool isMillimetre = sizeInMm.Unit == UnitType.Mm;
        Console.WriteLine($"Is millimetre unit? {isMillimetre}");
    }
}
