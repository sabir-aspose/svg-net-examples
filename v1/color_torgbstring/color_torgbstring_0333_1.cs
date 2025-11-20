using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a color – here we use FromRgba (alpha is optional for the string)
        Color myColor = Color.FromRgba(34, 139, 34, 255);   // forest‑green

        // Get the CSS rgb() representation
        string rgbString = myColor.ToRgbString();

        // Show the result
        Console.WriteLine($"The color as rgb() string: {rgbString}");
        // Output: The color as rgb() string: rgb(34, 139, 34)
    }
}
