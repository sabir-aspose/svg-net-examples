using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // OKLCH colour: L = 0.6, C = 0.12, h = 250°
        string oklchCss = "oklch(0.6 0.12 250)";

        // Parse the CSS string – FromString understands OKLCH format
        Color okColor = Color.FromString(oklchCss);

        // Show the resulting RGBA values
        Console.WriteLine($"Red   : {okColor.Red}");
        Console.WriteLine($"Green : {okColor.Green}");
        Console.WriteLine($"Blue  : {okColor.Blue}");
        Console.WriteLine($"Alpha : {okColor.Alpha}");

        // Optional: get a human‑readable representation
        Console.WriteLine($"ToString(): {okColor.ToString()}");
    }
}
