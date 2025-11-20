using System;
using Aspose.Svg.Drawing;          // Color lives here

class Program
{
    static void Main()
    {
        // 1. Create a semi‑transparent orange color (A=200, R=255, G=165, B=0)
        Color orange = Color.FromRgba(255, 165, 0, 200);

        // 2. Encode the ARGB components into a single uint
        uint packed = orange.ToUint();

        // 3. Show the packed value (hex makes the ARGB layout obvious)
        Console.WriteLine($"Packed ARGB: 0x{packed:X8}");

        // 4. Re‑create the Color from the packed value (round‑trip test)
        Color roundTrip = Color.FromUint(packed);
        Console.WriteLine($"Round‑trip color: {roundTrip}");
    }
}
