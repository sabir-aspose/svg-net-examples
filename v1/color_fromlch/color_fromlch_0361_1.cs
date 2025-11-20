using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // Create a colour with L = 0.6, C = 0.4, H = 210° (a soft blue)
        Color lchColor = Color.FromLch(0.6f, 0.4f, 210f);

        // Show the colour in the default string representation (RGBA)
        Console.WriteLine("LCH colour -> " + lchColor.ToString());

        // If you need the colour as an integer ARGB value:
        int argb = lchColor.ToUint();   // method exists on Color (see ToUint docs)
        Console.WriteLine($"ARGB = 0x{argb:X8}");
    }
}
