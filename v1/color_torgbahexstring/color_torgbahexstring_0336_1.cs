using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a color with red=70, green=130, blue=180, alpha=200 (semi‑transparent)
        Color myColor = Color.FromRgba(70, 130, 180, 200);

        // Convert the color to a #RRGGBBAA string
        string hex = myColor.ToRgbaHexString();

        // Show the result
        Console.WriteLine($"RGBA hex string: {hex}");
        // Output: RGBA hex string: #4682B4C8
    }
}
