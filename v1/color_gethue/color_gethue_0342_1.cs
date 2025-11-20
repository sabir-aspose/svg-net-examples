using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a color from an ARGB value (here: opaque green)
        Color green = Color.FromUint(0xFF00FF00);

        // Retrieve the hue (0‑360 degrees)
        float hue = green.GetHue();

        Console.WriteLine($"The hue of {green.ToString()} is {hue}°");
    }
}
