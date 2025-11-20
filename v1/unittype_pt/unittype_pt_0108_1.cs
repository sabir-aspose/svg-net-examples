using System;
using Aspose.Svg.Drawing;   // contains UnitType

class Program
{
    static void Main()
    {
        // 1. Get the point unit
        UnitType pt = UnitType.Pt;          // measurement is in points

        // 2. Convert the UnitType to its string representation (explicit operator)
        string ptName = (string)pt;

        // 3. Show the result
        Console.WriteLine($"UnitType.Pt = \"{ptName}\"  // measurement is in points");
    }
}
