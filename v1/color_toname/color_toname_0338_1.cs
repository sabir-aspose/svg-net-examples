using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // Create a color that is a CSS named color (red)
        // The constructor takes ARGB components: A, R, G, B
        Color red = new Color(255, 255, 0, 0);   // opaque red

        // Ask Aspose.SVG for the CSS name
        string name = red.ToName();

        Console.WriteLine($"The color is: {name}");   // prints "red"

        // A color that has no CSS name
        Color custom = new Color(255, 123, 45, 67);
        Console.WriteLine($"Custom color name: '{custom.ToName()}'"); // prints empty string
    }
}
