using System;
using Aspose.Svg.Builder;      // ColorBuilder lives here
using Aspose.Svg.Drawing;     // Color class lives here

class Program
{
    static void Main()
    {
        // 1. Build a concrete colour – e.g. #FF8800 (orange)
        string orange = new ColorBuilder()
                            .Color(Color.FromRgb(255, 136, 0)) // set the colour
                            .Build();                           // get the string

        // 2. Build the CSS keyword "currentColor"
        string current = new ColorBuilder()
                            .Current()   // set to currentColor
                            .Build();    // get the string

        // 3. Show the results (they can be used in SVG attributes)
        Console.WriteLine($"orange  = {orange}");   // → orange  = rgb(255,136,0)
        Console.WriteLine($"current = {current}"); // → current = currentColor
    }
}
