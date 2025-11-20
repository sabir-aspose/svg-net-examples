using System;
using Aspose.Svg.Drawing;   // contains Unit, Angle, UnitType

class Program
{
    static void Main()
    {
        // 100 gradians = 90 degrees
        double grads = 100.0;

        // Create an Angle expressed in gradians
        Angle angle = Unit.FromGradians(grads);

        // Show the created Angle and its unit type
        Console.WriteLine($"Angle value : {angle}");
        Console.WriteLine($"Unit type   : {angle.UnitType}");   // should be UnitType.Grad
    }
}
