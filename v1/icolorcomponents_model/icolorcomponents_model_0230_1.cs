using System;
using Aspose.Svg.Drawing;   // contains Color, IColorComponents, ColorModel

class Program
{
    static void Main()
    {
        // 1. Create a Color (here: opaque orange)
        Color orange = new Color(255, 165, 0);   // RGB = (255,165,0)

        // 2. Convert the Color to a specific colour model – e.g., HSL
        IColorComponents comps = orange.Convert(ColorModel.Hsl);

        // 3. Read the model that the components belong to
        ColorModel model = comps.Model;

        // 4. Output the model name and the component values
        Console.WriteLine($"Model: {model}");                     // Hsl
        Console.WriteLine($"Components: {string.Join(", ", comps.Components)}");
        Console.WriteLine($"Alpha: {comps.Alpha}");
    }
}
