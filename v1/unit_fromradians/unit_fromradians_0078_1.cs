using System;
using Aspose.Svg.Drawing;   // contains Unit and Angle classes

class Program
{
    static void Main()
    {
        // 45 degrees = π/4 radians
        double radians = Math.PI / 4;

        // Create an Angle object from radians
        Angle angle = Unit.FromRadians(radians);

        // Show the internal value (the Angle’s ToString implementation)
        Console.WriteLine($"Angle in radians: {angle}");
    }
}
