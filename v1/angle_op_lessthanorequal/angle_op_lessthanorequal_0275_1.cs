using System;
using Aspose.Svg.Drawing;          // Angle lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Angle objects.  The concrete constructors are not shown in the docs,
        // but any valid way of constructing an Angle (e.g., from degrees, radians, etc.) works.
        Angle angleA = new Angle(45, AngleUnit.Degree);   // 45°
        Angle angleB = new Angle(0.785398, AngleUnit.Radian); // ≈45° in radians

        // Use the <= operator (internally calls Angle.op_LessThanOrEqual)
        bool result = angleA <= angleB;

        Console.WriteLine($"{angleA} <= {angleB}  →  {result}");
        // Expected output: True (because both represent the same angle)
    }
}
