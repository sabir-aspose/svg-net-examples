using System;
using Aspose.Svg.Drawing;      // Time, Unit

class Program
{
    static void Main()
    {
        // Create two Time objects – 3 seconds and 5 seconds
        Time t1 = Unit.FromSeconds(3);
        Time t2 = Unit.FromSeconds(5);

        // Use the < operator (Time.op_LessThan) to compare them
        bool isLess = t1 < t2;

        Console.WriteLine($"t1 = {t1}");   // prints "3s"
        Console.WriteLine($"t2 = {t2}");   // prints "5s"
        Console.WriteLine($"t1 < t2 ? {isLess}");
        // Output: t1 < t2 ? True
    }
}
