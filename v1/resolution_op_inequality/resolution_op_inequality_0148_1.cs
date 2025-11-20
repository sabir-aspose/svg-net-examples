using System;
using Aspose.Svg.Drawing;   // Resolution lives in this namespace

class Program
{
    static void Main()
    {
        // Implicit conversion from numeric DPI to Resolution
        Resolution resA = 96;   // 96 dpi
        Resolution resB = 72;   // 72 dpi
        Resolution resC = 96;   // another 96 dpi instance

        // Use the != operator – internally calls Resolution.op_Inequality
        bool aNotEqualB = resA != resB;
        bool aNotEqualC = resA != resC;

        Console.WriteLine($"resA != resB : {aNotEqualB}"); // True
        Console.WriteLine($"resA != resC : {aNotEqualC}"); // False
    }
}
