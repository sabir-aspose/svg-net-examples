using System;
using Aspose.Svg;                 // core Aspose.SVG namespace
using Aspose.Svg.Builder;        // contains ColorBuilder
using Aspose.Svg.Drawing;        // contains Color

class Program
{
    static void Main()
    {
        // 1. Create a ColorBuilder instance
        var cb = new ColorBuilder();

        // 2. Set a concrete colour (red) using a Color object
        Color red = Color.FromRgb(255, 0, 0);   // RGB values 0‑255
        cb.Color(red);                         // chainable

        // 3. Build the string representation
        string cssRed = cb.Build();            // "rgb(255,0,0)"
        Console.WriteLine($"Explicit colour: {cssRed}");

        // 4. Re‑use the builder to represent the CSS keyword "currentColor"
        string cssCurrent = cb.Current().Build(); // "currentColor"
        Console.WriteLine($"Keyword colour: {cssCurrent}");
    }
}
