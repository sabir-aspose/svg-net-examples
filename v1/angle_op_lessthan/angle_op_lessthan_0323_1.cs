using System;
using Aspose.Svg.Drawing;   // Angle, Unit are defined here

class Program
{
    static void Main()
    {
        // Create two Angle objects (values are in gradians)
        Angle angleA = Unit.FromGradians(50);   // 50 gradians
        Angle angleB = Unit.FromGradians(100);  // 100 gradians

        // Use the overloaded < operator (Angle.op_LessThan)
        bool isLess = angleA < angleB;

        Console.WriteLine($"angleA ({angleA}) < angleB ({angleB}) ? {isLess}");
        // Output: angleA (50 grad) < angleB (100 grad) ? True
    }
}
