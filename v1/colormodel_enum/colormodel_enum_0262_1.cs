using System;
using Aspose.Svg.Drawing;          // contains Color, ColorModel, IColorComponents

class Program
{
    static void Main()
    {
        // 1. Create a colour (here: a bright orange)
        Color orange = Color.FromArgb(255, 255, 165, 0);   // A,R,G,B

        // 2. Convert it to the HSL colour model
        IColorComponents hsl = orange.Convert(ColorModel.Hsl);

        // 3. Show the model name and the component values
        Console.WriteLine($"Model: {hsl.Model}");
        Console.WriteLine($"H = {hsl.Components[0]:F2}");
        Console.WriteLine($"S = {hsl.Components[1]:F2}");
        Console.WriteLine($"L = {hsl.Components[2]:F2}");

        // 4. (Optional) Convert to another model, e.g., Cmyk
        IColorComponents cmyk = orange.Convert(ColorModel.Cmyk);
        Console.WriteLine($"\nCmyk: C={cmyk.Components[0]:F2}, " +
                          $"M={cmyk.Components[1]:F2}, " +
                          $"Y={cmyk.Components[2]:F2}, " +
                          $"K={cmyk.Components[3]:F2}");
    }
}
