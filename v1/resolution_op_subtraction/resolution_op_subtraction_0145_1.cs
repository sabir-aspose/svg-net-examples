using System;
using Aspose.Svg.Drawing;   // Resolution lives in this namespace

class Program
{
    static void Main()
    {
        // Implicit conversion from double (or float) to Resolution
        Resolution dpiA = 96;   // 96 dpi
        Resolution dpiB = 72;   // 72 dpi

        // Subtract the two resolutions – uses Resolution.op_Subtraction
        Resolution diff = dpiA - dpiB;

        // Show the result (the struct’s default ToString prints the value)
        Console.WriteLine($"Resulting resolution: {diff}");
    }
}
