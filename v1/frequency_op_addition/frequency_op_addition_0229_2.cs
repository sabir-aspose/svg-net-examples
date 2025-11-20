using System;
using Aspose.Svg.Drawing;          // Frequency, Unit are in this namespace

class Program
{
    static void Main()
    {
        // Create two Frequency objects (10 Hz and 2 kHz)
        Frequency f1 = Unit.FromHertz(10);          // 10 Hz
        Frequency f2 = Unit.FromKiloHertz(2);       // 2 kHz = 2000 Hz

        // Add them using the overloaded + operator (calls Frequency.op_Addition)
        Frequency sum = f1 + f2;

        // The result is also a Frequency; you can inspect its value via ToString()
        Console.WriteLine($"Sum = {sum}");
        // Example output: Sum = 2010 Hz (the exact format depends on Frequency.ToString())
    }
}
