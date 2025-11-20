using System;
using Aspose.Svg.Drawing;   // Unit, UnitType live here

class Program
{
    static void Main()
    {
        // 1. Create a length of 150 pixels.
        //    The Unit constructor (value, unitType) is part of the API
        //    (the exact overload is not shown in the docs, but this pattern
        //    is the usual way to combine a numeric value with a UnitType).
        Unit lengthInPx = new Unit(150, UnitType.Px);

        // 2. Show the numeric value and its unit type.
        Console.WriteLine($"Value : {lengthInPx.Value}");
        Console.WriteLine($"Unit  : {(string)lengthInPx.UnitType}");   // explicit conversion to string

        // 3. The same UnitType can be used elsewhere, e.g. when setting an SVG attribute.
        //    (Here we just demonstrate the string form.)
        string unitString = (string)UnitType.Px;   // "px"
        Console.WriteLine($"UnitType.Px as string = \"{unitString}\"");
    }
}
