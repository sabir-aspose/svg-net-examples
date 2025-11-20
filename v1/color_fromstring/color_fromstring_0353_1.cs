using System;
using Aspose.Svg.Drawing;          // Color class lives here

class Program
{
    static void Main()
    {
        // Parse a CSS colour string – any supported format works.
        Color c1 = Color.FromString("rgb(34, 139, 34)");   // forest‑green
        Color c2 = Color.FromString("#1E90FF");           // dodger‑blue (hex)
        Color c3 = Color.FromString("hsl(120, 100%, 25%)"); // dark‑green

        // Show the parsed colour in a few different string forms.
        Console.WriteLine("c1 (RGB)   : " + c1.ToRgbString());
        Console.WriteLine("c1 (Hex)   : " + c1.ToRgbHexString());

        Console.WriteLine("c2 (RGB)   : " + c2.ToRgbString());
        Console.WriteLine("c2 (Hex)   : " + c2.ToRgbHexString());

        Console.WriteLine("c3 (RGB)   : " + c3.ToRgbString());
        Console.WriteLine("c3 (Hex)   : " + c3.ToRgbHexString());
    }
}
