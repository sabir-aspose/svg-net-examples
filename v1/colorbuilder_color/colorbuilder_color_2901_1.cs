using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Builder;        // contains ColorBuilder
using Aspose.Svg.Drawing;        // contains Color

class Program
{
    static void Main()
    {
        // 1. Create a colour – pure red (R=255, G=0, B=0, A=255)
        Color red = new Color(255, 0, 0, 255);

        // 2. Build the colour string with ColorBuilder
        string cssColor = new ColorBuilder()
                              .Color(red)   // set the colour
                              .Build();     // get the string representation

        // 3. Use the result (e.g., write to console or embed in SVG)
        Console.WriteLine($"SVG colour string: {cssColor}");
        // Output: SVG colour string: #ff0000
    }
}
