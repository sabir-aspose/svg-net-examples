using System;
using Aspose.Svg.Drawing;   // contains Unit, Frequency, etc.

class Program
{
    static void Main()
    {
        // Create a Frequency of 440 Hz (standard musical A tone)
        Frequency toneFreq = Unit.FromHertz(440.0);

        // The Frequency object can now be passed to SVG APIs that expect a frequency.
        // For demonstration we just write its type and value (ToString is inherited from Object).
        Console.WriteLine($"Created a Frequency object of type: {toneFreq.GetType().Name}");
        // If Frequency overrides ToString you would see the numeric value, otherwise you just see the type name.
    }
}
