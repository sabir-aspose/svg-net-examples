using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a fully‑opaque orange colour (R=255, G=165, B=0)
        Color orange = Color.FromRgb(255, 165, 0);

        // Encode the colour into an int (ARGB format)
        int argb = orange.ToInt();

        // Show the result – the high‑byte is Alpha (255 = opaque)
        Console.WriteLine($"ARGB int: 0x{argb:X8}  ({argb})");
    }
}
