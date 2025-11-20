using System;
using Aspose.Svg.Drawing;   // Resolution lives in this namespace

class Program
{
    static void Main()
    {
        // Implicit conversion from double to Resolution (value is DPI)
        Resolution lowRes  = 96.0;   // 96 dpi
        Resolution highRes = 300.0;  // 300 dpi

        // Use the overloaded comparison operator ( > )
        bool highIsHigher = highRes > lowRes;

        Console.WriteLine($"Low resolution  : {lowRes}");
        Console.WriteLine($"High resolution : {highRes}");
        Console.WriteLine($"Is high > low ? {highIsHigher}");
    }
}
