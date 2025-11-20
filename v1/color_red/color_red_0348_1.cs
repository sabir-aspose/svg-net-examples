using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // Create a fully opaque orange color (R=255, G=165, B=0)
        Color orange = Color.FromRgba(255, 165, 0, 255);

        // Read the red component (0‑1 range)
        float redComponent = orange.Red;

        // Show the value
        Console.WriteLine($"Red component of orange = {redComponent:F2}");
        // Output: Red component of orange = 1.00
    }
}
