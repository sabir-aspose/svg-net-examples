using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // Create a color – you can use any factory method you like.
        // Here we build an opaque orange (R=255, G=165, B=0, A=255).
        Color orange = Color.FromRgba(255, 165, 0, 255);

        // Convert the color to a #RRGGBB string.
        string hex = orange.ToRgbHexString();

        // Show the result.
        Console.WriteLine($"RGB hex representation: {hex}");
        // Output: RGB hex representation: #FFA500
    }
}
