using System;
using Aspose.Svg.Drawing;          // Angle lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Angle objects.
        // (The actual constructor may differ – use the overload that fits your code, e.g. Angle.FromDegrees). 
        Angle a = new Angle(45);   // 45 degrees
        Angle b = new Angle(30);   // 30 degrees

        // Use the >= operator (internally calls Angle.op_GreaterThanOrEqual)
        bool result = a >= b;

        Console.WriteLine($"Is {a} >= {b} ? {result}");
        // Expected output: Is 45° >= 30° ? True
    }
}
