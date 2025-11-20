using System;
using Aspose.Svg.Drawing;   // contains Unit, UnitType, Angle

class Program
{
    static void Main()
    {
        // 1. Create an Angle that represents 90° (π/2 radians)
        Angle angle = Unit.FromRadians(Math.PI / 2);

        // 2. Check the unit type – it must be UnitType.Rad
        UnitType type = angle.UnitType;          // property from Unit base class
        Console.WriteLine($"Unit type enum: {type}");

        // 3. Convert the enum to its string representation (explicit cast)
        string typeName = (string)type;
        Console.WriteLine($"Unit type as string: {typeName}");
    }
}
