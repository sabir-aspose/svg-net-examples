using System;
using Aspose.Svg.Drawing;          // IColorComponents, Color

class Program
{
    static void Main()
    {
        // 1. Start with an opaque red color (alpha = 1.0)
        Color red = new Color(1.0f, 0.0f, 0.0f);   // R,G,B as floats (0‑1)

        // 2. Create a semi‑transparent version (alpha = 0.4)
        Color semiTransparentRed = red.WithAlpha(0.4f);

        // 3. The Color class implements IColorComponents, so we can read Alpha:
        IColorComponents comps = semiTransparentRed;   // cast to the interface
        float alpha = comps.Alpha;                     // <-- the property we are interested in

        Console.WriteLine($"Alpha component = {alpha}");
        // Output: Alpha component = 0.4
    }
}
