using System;
using Aspose.Svg.Drawing;   // Resolution lives in this namespace

class Program
{
    static void Main()
    {
        // Implicit conversion from double/float to Resolution (dpi)
        Resolution resA = 300.0;   // 300 dpi
        Resolution resB = 150.0f;  // 150 dpi

        // Use the overloaded >= operator
        bool aIsAtLeastB = resA >= resB;
        bool bIsAtLeastA = resB >= resA;

        Console.WriteLine($"resA ({resA}) >= resB ({resB}) ? {aIsAtLeastB}");
        Console.WriteLine($"resB ({resB}) >= resA ({resA}) ? {bIsAtLeastA}");
    }
}
