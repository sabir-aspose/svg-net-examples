using System;
using Aspose.Svg.Drawing;   // contains Unit, UnitType, Length

class Program
{
    static void Main()
    {
        // Create a Length that is 5 centimeters long
        Length length = Unit.FromCentimeters(5);

        // Output the value and its unit type
        Console.WriteLine($"Length value: {length}");               // prints "5cm"
        Console.WriteLine($"Unit type: {length.UnitType}");        // prints "Cm"

        // Optional: compare with the static UnitType.Cm field
        bool isCentimeter = length.UnitType == UnitType.Cm;
        Console.WriteLine($"Is centimeter? {isCentimeter}");
    }
}
