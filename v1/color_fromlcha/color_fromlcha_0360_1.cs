using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Luminance, Chroma, Hue, Alpha (all as floats)
        float l = 0.6f;   // 60 % lightness
        float c = 0.3f;   // moderate chroma
        float h = 210f;   // hue = 210° (bluish)
        float a = 0.9f;   // 90 % opacity

        // Create the colour from LCH‑A components
        Color lchaColor = Color.FromLcha(l, c, h, a);

        // Show the colour as an RGBA string (Color overrides ToString)
        Console.WriteLine("LCH‑A colour → " + lchaColor.ToString());
    }
}
