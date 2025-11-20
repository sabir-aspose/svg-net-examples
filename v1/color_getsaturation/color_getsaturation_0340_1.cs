using System;
using Aspose.Svg.Drawing;          // Color class lives here

class Program
{
    static void Main()
    {
        // Create a fully‑saturated red colour (R=255, G=0, B=0, A=255)
        // The Color class provides a constructor that accepts ARGB components.
        Color red = new Color(255, 255, 0, 0);   // A,R,G,B

        // Retrieve the saturation value (expected to be 1.0 for pure red)
        float saturation = red.GetSaturation();

        Console.WriteLine($"Saturation of the colour is {saturation}");
    }
}
