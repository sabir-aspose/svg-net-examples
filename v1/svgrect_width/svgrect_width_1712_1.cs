using System;
using Aspose.Svg.Drawing;   // SVGRect lives here

class Program
{
    static void Main()
    {
        // Create a rectangle description in user units
        SVGRect rect = new SVGRect
        {
            X = 10,          // left‑hand coordinate
            Y = 20,          // top‑hand coordinate
            Width = 150,     // <-- the property we are interested in
            Height = 80
        };

        // Use the Width value – e.g., write it to the console
        Console.WriteLine($"Rectangle width = {rect.Width} user units");

        // Change the width (allowed because this instance is not read‑only)
        rect.Width = 200;
        Console.WriteLine($"New rectangle width = {rect.Width} user units");
    }
}
