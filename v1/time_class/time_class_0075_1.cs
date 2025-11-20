using System;
using Aspose.Svg.Drawing;          // Time, Unit, UnitType

class Program
{
    static void Main()
    {
        // Create two Time objects – one in seconds, one in milliseconds
        Time t1 = Unit.FromSeconds(2.5);        // 2.5 s
        Time t2 = Unit.FromMilliseconds(500);  // 0.5 s

        // Add them (operator + is supported)
        Time total = t1 + t2;   // 3.0 s

        // Show the raw numeric value (default unit)
        Console.WriteLine($"Total time (default unit): {total.GetValue()}");

        // Show the value converted to milliseconds
        double ms = total.GetValue(UnitType.Milliseconds);
        Console.WriteLine($"Total time in ms: {ms}");

        // String representation – useful when writing SVG attributes
        Console.WriteLine($"String form: {total}");
    }
}
