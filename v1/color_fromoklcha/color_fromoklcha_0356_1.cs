using System;
using Aspose.Svg.Drawing;   // <-- Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Create a colour in the LCH‑A colour space:
        //   luminance = 0.6 (0‑1 range)
        //   chroma    = 0.3 (0‑1 range)
        //   hue       = 120° (0‑360)
        //   alpha     = 1.0 (fully opaque)
        Color lchColor = Color.FromLcha(0.6f, 0.3f, 120f, 1.0f);

        // Show the colour in the default RGBA string format
        Console.WriteLine("LCH‑A colour -> " + lchColor.ToString());
    }
}
