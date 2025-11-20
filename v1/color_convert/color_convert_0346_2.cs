using System;
using Aspose.Svg.Drawing;          // Color, ColorModel, IColorComponents

class Program
{
    static void Main()
    {
        // 1. Create a Color (pure red)
        Color red = Color.FromRgb(255, 0, 0);

        // 2. Convert the color to the HSL model
        IColorComponents hsl = red.Convert(ColorModel.Hsl);

        // 3. Output the HSL components
        Console.WriteLine($"H: {hsl.H}, S: {hsl.S}, L: {hsl.L}");
    }
}
