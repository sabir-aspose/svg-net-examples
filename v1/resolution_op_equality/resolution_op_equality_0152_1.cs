using System;
using Aspose.Svg.Drawing;   // Resolution lives in this namespace

class Program
{
    static void Main()
    {
        // Implicit conversion from numeric literals to Resolution
        Resolution resA = 96.0;   // 96 dpi
        Resolution resB = 96.0f;  // also 96 dpi
        Resolution resC = 72.0;   // 72 dpi

        // Equality check – uses Resolution.op_Equality internally
        bool aEqualsB = resA == resB;   // true
        bool aEqualsC = resA == resC;   // false

        Console.WriteLine($"resA == resB : {aEqualsB}");
        Console.WriteLine($"resA == resC : {aEqualsC}");
    }
}
