using System;
using Aspose.Svg.Drawing;          // Frequency, Unit, UnitType

class Program
{
    static void Main()
    {
        // Create two Frequency objects – 440 Hz and 0.5 kHz
        Frequency f1 = Unit.FromHertz(440);          // 440 Hz
        Frequency f2 = Unit.FromKiloHertz(0.5);      // 0.5 kHz = 500 Hz

        // Add them (operator + is supported)
        Frequency sum = f1 + f2;                     // 940 Hz

        // Show raw values
        Console.WriteLine($"f1 = {f1.GetValue()} {f1.UnitType}");
        Console.WriteLine($"f2 = {f2.GetValue()} {f2.UnitType}");

        // Show the sum in different units
        Console.WriteLine($"Sum = {sum.GetValue()} {sum.UnitType}");
        Console.WriteLine($"Sum = {sum.GetValue(UnitType.KHz)} kHz");
    }
}
