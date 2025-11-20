using System;
using Aspose.Svg.DataTypes;   // SVGRect, SVGLength, etc.

class Program
{
    static void Main()
    {
        // 1. Create a rectangle instance.
        SVGRect rect = new SVGRect();

        // 2. Set some of its properties.
        //    (Only the Y property is explicitly documented, but the other
        //     members behave the same way in practice.)
        rect.Y = new SVGLength(40);          // Y‑coordinate = 40 units
        rect.X = new SVGLength(10);          // X‑coordinate = 10 units
        rect.Width  = new SVGLength(120);    // width  = 120 units
        rect.Height = new SVGLength(80);     // height = 80 units

        // 3. Get the string representation.
        string rectInfo = rect.ToString();

        // 4. Output it.
        Console.WriteLine("Rectangle description:");
        Console.WriteLine(rectInfo);
    }
}
