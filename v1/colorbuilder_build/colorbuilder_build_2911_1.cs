using System;
using System.Drawing;          // for System.Drawing.Color
using Aspose.Svg.Builder;      // ColorBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Build a hex colour from a System.Drawing.Color
        var hexColor = new ColorBuilder()
                           .Color(Color.FromArgb(255, 0, 0))   // red
                           .Build();                           // -> "#FF0000"

        Console.WriteLine($"Hex colour: {hexColor}");

        // 2️⃣ Build the CSS keyword “currentColor”
        var current = new ColorBuilder()
                          .Current()   // sets to the CSS keyword
                          .Build();    // -> "currentColor"

        Console.WriteLine($"Keyword colour: {current}");

        // 3️⃣ Use the string in an SVG attribute (demo only)
        string svgFragment = $"<rect width=\"100\" height=\"100\" fill=\"{hexColor}\"/>";
        Console.WriteLine($"SVG snippet: {svgFragment}");
    }
}
