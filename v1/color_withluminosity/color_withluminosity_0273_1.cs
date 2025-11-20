using System;
using Aspose.Svg.Drawing;          // Color lives here

class Program
{
    static void Main()
    {
        // Start with a predefined color (pure red)
        Color original = Color.Red;

        // Change its luminosity to 0.3 (range 0‑1)
        Color dimRed = original.WithLuminosity(0.3f);

        // Show the effect
        Console.WriteLine($"Original  luminosity: {original.GetLuminosity():F2}");
        Console.WriteLine($"Dimmed red luminosity: {dimRed.GetLuminosity():F2}");

        // Optional: display the ARGB integer value
        Console.WriteLine($"Dimmed red ARGB: 0x{dimRed.ToInt():X8}");
    }
}
