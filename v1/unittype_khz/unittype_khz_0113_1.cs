using System;
using Aspose.Svg.Drawing;          // Unit, UnitType, Frequency

class Program
{
    static void Main()
    {
        // Create a Frequency value of 3.5 kHz
        Frequency freqKHz = Unit.FromKiloHertz(3.5);

        // Show the original unit type (kilo‑hertz)
        Console.WriteLine($"Original unit: {freqKHz.UnitType}");   // → KHz

        // Get the numeric value in its own unit
        double valueInKHz = freqKHz.GetValue();                  // 3.5
        Console.WriteLine($"Value: {valueInKHz} kHz");

        // Convert the same frequency to hertz
        double valueInHz = freqKHz.GetValue(UnitType.Hz);        // 3500
        Console.WriteLine($"Converted: {valueInHz} Hz");
    }
}
