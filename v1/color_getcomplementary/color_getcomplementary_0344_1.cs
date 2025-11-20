using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // 1. Create a colour from a CSS string (hex, rgb, etc.).
        Color original = Color.FromString("#ff5733");   // a reddish‑orange

        // 2. Get its complementary colour.
        Color complementary = original.GetComplementary();

        // 3. Show the result.  ToName() returns the CSS name if one exists,
        //    otherwise it returns an empty string.
        Console.WriteLine($"Original colour : #ff5733");
        Console.WriteLine($"Complementary    : {complementary.ToName()}");
    }
}
