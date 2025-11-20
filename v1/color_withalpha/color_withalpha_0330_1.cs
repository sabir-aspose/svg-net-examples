using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create an opaque red color (alpha = 1)
        Color red = Color.FromRgb(255, 0, 0);

        // 2. Produce a semi‑transparent version (50 % opacity)
        Color redHalfTransparent = red.WithAlpha(0.5f);

        // 3. Show the two colors
        Console.WriteLine("Opaque red:          " + red.ToString());
        Console.WriteLine("50 % transparent red:" + redHalfTransparent.ToString());
    }
}
