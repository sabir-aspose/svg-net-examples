using System;
using Aspose.Svg.Drawing;          // Frequency and Unit live here

class Program
{
    static void Main()
    {
        // Create two Frequency objects – 5 kHz and 1500 Hz
        Frequency f1 = Unit.FromKiloHertz(5);   // 5 kHz
        Frequency f2 = Unit.FromHertz(1500);    // 1500 Hz

        // Subtract: result = f1 – f2
        Frequency diff = f1 - f2;               // uses Frequency.op_Subtraction

        // Show the numeric value (in hertz) – Frequency exposes its value via ToString()
        Console.WriteLine($"Difference: {diff}");
        // If you need the raw double value you can cast or use appropriate property
        // (the API documentation does not list a direct property, so ToString is safe).
    }
}
