using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGAngle

class Program
{
    static void Main()
    {
        // 1. Create a new SVGAngle instance.
        //    (The constructor is public – the class derives from SVGValueType.)
        SVGAngle angle = new SVGAngle();

        // 2. Set the angle value in degrees.
        angle.Value = 45f;                 // 45 degrees
        // The library automatically updates ValueAsString and ValueInSpecifiedUnits.

        // 3. Inspect the unit type – it should be the DEG constant.
        Console.WriteLine($"Unit type: {angle.UnitType}");               // e.g. 1
        Console.WriteLine($"Is degrees? {angle.UnitType == SVGAngle.SVG_ANGLETYPE_DEG}");

        // 4. Show the different representations.
        Console.WriteLine($"Value (deg)          : {angle.Value}");
        Console.WriteLine($"ValueAsString        : {angle.ValueAsString}"); // "45deg"
        Console.WriteLine($"ValueInSpecifiedUnits: {angle.ValueInSpecifiedUnits}");

        // 5. Use ToString() – it returns the same string representation.
        Console.WriteLine($"ToString()           : {angle.ToString()}");
    }
}
