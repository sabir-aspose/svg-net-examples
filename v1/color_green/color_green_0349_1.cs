using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a color: 70 % red, 120 % green, 30 % blue, fully opaque
        Color myColor = Color.FromRgba(70, 120, 30, 255);

        // Read the green component (float in the range 0‑255)
        float greenValue = myColor.Green;

        Console.WriteLine($"Green component = {greenValue}");
        // Output: Green component = 120
    }
}
