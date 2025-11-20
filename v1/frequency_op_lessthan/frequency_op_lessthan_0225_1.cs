using System;
using Aspose.Svg.Drawing;          // Frequency and Unit live here

class Program
{
    static void Main()
    {
        // Create two Frequency objects (in hertz)
        Frequency f1 = Unit.FromHertz(440.0);   // A4 note
        Frequency f2 = Unit.FromHertz(880.0);   // A5 note

        // Use the overloaded < operator (Frequency.op_LessThan)
        bool isLess = f1 < f2;

        Console.WriteLine($"{f1.Value} Hz < {f2.Value} Hz  =>  {isLess}");
        // Output: 440 Hz < 880 Hz  =>  True
    }
}
