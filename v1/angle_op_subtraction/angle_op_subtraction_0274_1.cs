using System;
using Aspose.Svg.Drawing;          // Namespace that contains Angle and Unit

class Program
{
    static void Main()
    {
        // Create two angles – 90° and 30° (both expressed in radians)
        Angle angleA = Unit.FromRadians(Math.PI / 2);   // 90 degrees
        Angle angleB = Unit.FromRadians(Math.PI / 6);   // 30 degrees

        // Subtract: result = 90° – 30° = 60°
        Angle result = angleA - angleB;   // calls Angle.op_Subtraction

        // Show the numeric value (in radians) – you can convert as needed
        Console.WriteLine($"Result (radians): {result.Value}");
        // If you need degrees:
        Console.WriteLine($"Result (degrees): {result.Value * 180 / Math.PI}");
    }
}
