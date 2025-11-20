using System;
using Aspose.Svg.Drawing;   // Color lives here

class Program
{
    static void Main()
    {
        // Create a CMYK color: 0% cyan, 50% magenta, 50% yellow, 0% black
        Color cmykColor = Color.FromCmyk(
            cyan: 0.0f,
            magenta: 0.5f,
            yellow: 0.5f,
            key: 0.0f);

        // Show the resulting RGBA representation
        Console.WriteLine("Created color: " + cmykColor.ToString());
    }
}
