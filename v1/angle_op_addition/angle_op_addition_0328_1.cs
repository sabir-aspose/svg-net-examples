using System;
using Aspose.Svg.Drawing;   // Angle, Unit are defined here

class Program
{
    static void Main()
    {
        // Create two angles – one 30°, one 0.5 rad (≈28.6479°)
        Angle a1 = Unit.FromDegrees(30.0);
        Angle a2 = Unit.FromRadians(0.5);

        // Add the angles using the overloaded + operator (Angle.op_Addition)
        Angle sum = a1 + a2;

        // Show that the operation succeeded (the type of sum is Angle)
        Console.WriteLine($"Angle a1 : 30°");
        Console.WriteLine($"Angle a2 : 0.5 rad");
        Console.WriteLine($"Sum (a1 + a2) is an Angle instance: {sum.GetType().Name}");
    }
}
