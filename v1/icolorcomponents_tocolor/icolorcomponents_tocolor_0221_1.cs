using System;
using Aspose.Svg.Drawing;          // Color, IColorComponents, ColorModel

class Program
{
    static void Main()
    {
        // 1. Create a Color (opaque orange)
        Color original = new Color(255, 165, 0, 255); // A,R,G,B

        // 2. Get its components in the RGB model
        IColorComponents comps = original.Convert(ColorModel.Rgb);

        // 3. Convert the components back to a Color object
        Color rebuilt = comps.ToColor();

        // 4. Show that the values are identical
        Console.WriteLine($"Original ARGB : {original.A}, {original.R}, {original.G}, {original.B}");
        Console.WriteLine($"Rebuilt  ARGB : {rebuilt.A}, {rebuilt.R}, {rebuilt.G}, {rebuilt.B}");
    }
}
