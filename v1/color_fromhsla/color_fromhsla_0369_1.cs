using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a semi‑transparent teal colour:
        // hue = 180° (cyan), saturation = 0.5, lightness = 0.5, alpha = 0.7
        Color teal = Color.FromHsla(180f, 0.5f, 0.5f, 0.7f);

        // Show the colour as an RGBA string (e.g. "rgba(64,191,191,0.70)")
        Console.WriteLine(teal.ToString());

        // If you need the 32‑bit ARGB integer representation:
        int argb = teal.ToInt();
        Console.WriteLine($"ARGB int: 0x{argb:X8}");
    }
}
