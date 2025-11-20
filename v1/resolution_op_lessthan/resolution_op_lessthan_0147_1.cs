using System;
using Aspose.Svg.Drawing;   // Resolution lives here

class Program
{
    static void Main()
    {
        // Implicit conversion from double (dpi) to Resolution
        Resolution lowRes  = 72;   // 72 dpi
        Resolution highRes = 300;  // 300 dpi

        // Use the overloaded < operator
        bool isLower = lowRes < highRes;

        Console.WriteLine($"lowRes ({lowRes.Dpi}) < highRes ({highRes.Dpi}) ? {isLower}");
        // Output: lowRes (72) < highRes (300) ? True
    }
}
