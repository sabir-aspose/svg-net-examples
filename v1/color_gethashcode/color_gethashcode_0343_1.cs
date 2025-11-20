using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Parse a CSS color string into a Color object
        Color red = Color.FromString("#FF0000");   // pure red

        // Get the hash code for the Color instance
        int hash = red.GetHashCode();

        // Show the result
        Console.WriteLine($"Color: {red.ToRgbHexString()}, HashCode: {hash}");
    }
}
