using System;
using Aspose.Svg.Drawing;   // contains Time and Unit classes

class Program
{
    static void Main()
    {
        // Create two Time values – 5 seconds and 2.5 seconds
        Time t1 = Unit.FromSeconds(5);          // 5 s
        Time t2 = Unit.FromSeconds(2.5);        // 2.5 s

        // Subtract: tResult = t1 - t2  (uses Time.op_Subtraction)
        Time tResult = t1 - t2;

        // Show the result (the internal value can be inspected via ToString)
        Console.WriteLine($"Result = {tResult}");
        // Expected output: Result = 2.5s (format depends on Time.ToString implementation)
    }
}
