using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a pure blue color (RGB 0,0,255)
        Color blueColor = Color.FromRgb(0, 0, 255);

        // Retrieve the blue component (float in the range 0‑1)
        float blueComponent = blueColor.Blue;

        Console.WriteLine($"Blue component = {blueComponent}");
        // Output: Blue component = 1
    }
}
