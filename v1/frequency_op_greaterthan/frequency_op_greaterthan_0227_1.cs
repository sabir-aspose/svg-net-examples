using System;
using Aspose.Svg.Drawing;   // Frequency and Unit live in this namespace

class Program
{
    static void Main()
    {
        // Create two Frequency objects – 440 Hz (A4) and 220 Hz (A3)
        Frequency a4 = Unit.FromHertz(440);
        Frequency a3 = Unit.FromHertz(220);

        // Use the overloaded > operator (Frequency.op_GreaterThan)
        bool a4IsHigher = a4 > a3;

        Console.WriteLine($"440 Hz > 220 Hz ? {a4IsHigher}");   // prints: True

        // The opposite comparison
        bool a3IsHigher = a3 > a4;
        Console.WriteLine($"220 Hz > 440 Hz ? {a3IsHigher}");   // prints: False
    }
}
