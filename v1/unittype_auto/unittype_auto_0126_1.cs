using System;
using Aspose.Svg.Drawing;          // UnitType lives here

class Program
{
    static void Main()
    {
        // Get the predefined Auto unit
        UnitType autoUnit = UnitType.Auto;

        // Show its string representation – the implicit conversion gives "auto"
        Console.WriteLine($"UnitType value: {autoUnit}");

        // If you need the literal string explicitly:
        string asString = (string)autoUnit;   // explicit conversion defined in the API
        Console.WriteLine($"Explicit string: \"{asString}\"");
    }
}
