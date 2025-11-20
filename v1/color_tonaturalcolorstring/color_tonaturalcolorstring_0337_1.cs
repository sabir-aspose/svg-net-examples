using System;
using Aspose.Svg.Drawing;          // Color class lives here

class Program
{
    static void Main()
    {
        // Parse any CSS colour string – here we use a bright orange.
        Color clr = Color.FromString("orange");

        // Convert to Natural‑color (NCol) string.
        // 2 = keep two decimal digits in the percentage part.
        string ncol = clr.ToNaturalColorString(2);

        Console.WriteLine($"NCol representation: {ncol}");
        // Example output:  NCol representation: R 33.33%
    }
}
