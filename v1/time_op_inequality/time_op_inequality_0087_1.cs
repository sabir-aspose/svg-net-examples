using System;
using Aspose.Svg.Drawing;   // Time lives in this namespace

class Program
{
    static void Main()
    {
        // In a real scenario the Time objects are usually obtained from
        // SVG animation timelines, SMIL, or created via a suitable constructor.
        // Here we just illustrate the comparison logic.

        Time t1 = new Time(0, 0, 0);   // e.g., 0 seconds
        Time t2 = new Time(0, 0, 1);   // e.g., 1 second

        // Use the != operator – internally it calls Time.op_Inequality
        bool areDifferent = t1 != t2;

        Console.WriteLine($"t1 != t2 → {areDifferent}");   // prints: True
    }
}
