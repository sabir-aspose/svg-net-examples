using System;
using Aspose.Svg.Drawing;          // IColorComponents, Color, ColorModel

class Program
{
    static void Main()
    {
        // Create a colour (opaque orange)
        Color orange = Color.FromArgb(255, 255, 165, 0);   // A,R,G,B

        // Convert the colour to the RGB model and get its components
        IColorComponents comps = orange.Convert(ColorModel.Rgb);

        // The Components property returns a float[] with the channel values
        float[] channels = comps.Components;   // [R, G, B] as floats 0‑255

        // Print the values
        Console.WriteLine($"Model: {comps.Model}");
        Console.WriteLine($"Alpha: {comps.Alpha}");
        Console.WriteLine($"Components: R={channels[0]}, G={channels[1]}, B={channels[2]}");
    }
}
