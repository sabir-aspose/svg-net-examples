using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a color with red=70, green=130, blue=180, alpha=200 (semi‑transparent)
        Color myColor = Color.FromRgba(70, 130, 180, 200);

        // Get the CSS rgba() representation
        string rgbaString = myColor.ToRgbaString();

        // Show the result
        Console.WriteLine($"The color as rgba string: {rgbaString}");
        // Output: The color as rgba string: rgba(70,130,180,200)
    }
}
