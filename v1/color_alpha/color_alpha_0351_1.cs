using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // Create a semi‑transparent red colour (alpha = 128 out of 255)
        Color redSemi = Color.FromRgba(255, 0, 0, 128);

        // Read its alpha component
        float originalAlpha = redSemi.Alpha;
        Console.WriteLine($"Original alpha = {originalAlpha}");

        // Create a fully opaque copy (alpha = 1.0)
        Color redOpaque = redSemi.WithAlpha(1.0f);
        Console.WriteLine($"New alpha after WithAlpha = {redOpaque.Alpha}");
    }
}
