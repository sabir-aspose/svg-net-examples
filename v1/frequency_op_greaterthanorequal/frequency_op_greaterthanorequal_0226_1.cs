using System;
using Aspose.Svg.Drawing;          // Frequency lives in this namespace

class Program
{
    static void Main()
    {
        // --------------------------------------------------------------
        // Create two Frequency objects.
        // Replace the constructor call with the one that matches your
        // version of Aspose.SVG (e.g., Frequency(double value, string unit)
        // or a factory method such as Frequency.FromHertz(...)).
        // --------------------------------------------------------------
        Frequency freqA = new Frequency(200, "Hz");   // 200 Hz
        Frequency freqB = new Frequency(150, "Hz");   // 150 Hz

        // Use the overloaded >= operator (internally calls op_GreaterThanOrEqual)
        bool isGreaterOrEqual = freqA >= freqB;

        Console.WriteLine($"{freqA} >= {freqB}  →  {isGreaterOrEqual}");
        // Expected output: 200 Hz >= 150 Hz  →  True
    }
}
