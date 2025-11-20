using System;
using Aspose.Svg.Drawing;          // Resolution lives here

class Program
{
    static void Main()
    {
        // Create two Resolution objects.
        // Implicit conversion from double (or float) is supported.
        Resolution resA = 72.0;          // 72 dpi
        Resolution resB = 96.0;          // 96 dpi

        // Add the two resolutions using the overloaded + operator.
        Resolution combined = resA + resB;   // 168 dpi

        // Show the result (the internal DPI value can be obtained via ToString())
        Console.WriteLine($"resA = {resA}");
        Console.WriteLine($"resB = {resB}");
        Console.WriteLine($"combined = {combined}");
    }
}
