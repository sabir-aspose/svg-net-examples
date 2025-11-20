using System;
using Aspose.Svg.Drawing;          // Length, Unit, UnitType

class Program
{
    static void Main()
    {
        // 1. Create a Length of 15 centimeters
        Length lenCm = Unit.FromCentimeters(15);

        // 2. Show the original value and its unit
        Console.WriteLine($"Original: {lenCm} (unit = {lenCm.UnitType})");

        // 3. Convert the same length to inches
        double inches = lenCm.GetValue(UnitType.Inch);
        Console.WriteLine($"In inches: {inches:F2} in");

        // 4. Convert to points (1pt = 1/72 inch)
        double points = lenCm.GetValue(UnitType.Point);
        Console.WriteLine($"In points: {points:F1} pt");

        // 5. Use the implicit conversion to a LengthOrAuto (e.g., for an SVG attribute)
        LengthOrAuto strokeWidth = lenCm;   // implicit operator
        Console.WriteLine($"Stroke width (LengthOrAuto): {strokeWidth}");
    }
}
