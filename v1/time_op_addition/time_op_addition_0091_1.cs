using System;
using Aspose.Svg.Drawing;          // Time and Unit live in this namespace

class Program
{
    static void Main()
    {
        // Create two Time values – 2.5 seconds and 1.75 seconds
        Time t1 = Unit.FromSeconds(2.5);
        Time t2 = Unit.FromSeconds(1.75);

        // Add them using the overloaded + operator (Time.op_Addition)
        Time total = t1 + t2;

        // Show the result (the ToString implementation prints the value and its unit)
        Console.WriteLine($"t1   = {t1}");
        Console.WriteLine($"t2   = {t2}");
        Console.WriteLine($"total = {total}");
    }
}
