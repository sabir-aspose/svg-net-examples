using System;
using Aspose.Svg.Drawing;   // Resolution lives here

class Program
{
    static void Main()
    {
        // Implicit conversion from double (dpi) to Resolution
        Resolution lowRes  = 72.0;   // 72 dpi
        Resolution highRes = 300.0;  // 300 dpi

        // Use the > operator (Resolution.op_GreaterThan)
        bool isHigher = highRes > lowRes;

        Console.WriteLine($"highRes ({highRes}) > lowRes ({lowRes}) ? {isHigher}");
        // Output: highRes (300 dpi) > lowRes (72 dpi) ? True
    }
}
