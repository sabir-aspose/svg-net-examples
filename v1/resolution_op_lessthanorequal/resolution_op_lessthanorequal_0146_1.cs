using System;
using Aspose.Svg.Drawing;   // Resolution lives in this namespace

class Program
{
    static void Main()
    {
        // Implicit conversion from numeric DPI to Resolution
        Resolution lowRes  = 72;   // 72 dpi
        Resolution highRes = 300;  // 300 dpi

        // Use the overloaded <= operator
        bool lowIsNotHigher = lowRes <= highRes;

        Console.WriteLine($"lowRes ({lowRes}) <= highRes ({highRes}) ? {lowIsNotHigher}");
        // Output: lowRes (72) <= highRes (300) ? True
    }
}
