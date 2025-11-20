using System;
using Aspose.Svg.Drawing;   // Numeric, Frequency, UnitType

class Program
{
    static void Main()
    {
        // Two concrete numeric objects – Frequency derives from Numeric
        Frequency freqA = new Frequency();   // default ctor (value = 0)
        Frequency freqB = new Frequency();   // default ctor (value = 0)

        // Treat them as Numeric to use the base‑class members
        Numeric nA = freqA;
        Numeric nB = freqB;

        // Show the raw value (default is 0)
        Console.WriteLine($"Raw value: {nA.GetValue()}");

        // Convert the value to an integer unit
        Console.WriteLine($"As Integer: {nA.GetValue(UnitType.Integer)}");

        // The overridden ToString() gives a readable representation
        Console.WriteLine($"String form: {nA}");

        // Compare two numeric values (0 vs 0 → 0)
        int cmp = nA.CompareTo(nB);
        Console.WriteLine($"CompareTo result: {cmp}");
    }
}
