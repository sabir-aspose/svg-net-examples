using System;
using Aspose.Svg.Drawing;          // Angle, Unit, UnitType

class Program
{
    static void Main()
    {
        // Create two angles – one in degrees, one in radians
        Angle degAngle = Unit.FromDegrees(45);          // 45°
        Angle radAngle = Unit.FromRadians(Math.PI / 4); // ≈45°

        // Add the angles (operator + returns a new Angle)
        Angle sum = degAngle + radAngle;

        // Show the values in different units
        Console.WriteLine($"degAngle  = {degAngle.GetValue()} {degAngle.UnitType}");
        Console.WriteLine($"radAngle  = {radAngle.GetValue()} {radAngle.UnitType}");
        Console.WriteLine($"sum (deg) = {sum.GetValue(UnitType.Degrees)} degrees");
        Console.WriteLine($"sum (rad) = {sum.GetValue(UnitType.Radians)} radians");

        // Equality check (should be true because both represent 45°)
        Console.WriteLine($"degAngle == radAngle ? {degAngle == radAngle}");
    }
}
