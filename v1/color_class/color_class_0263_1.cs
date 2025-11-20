using System;
using Aspose.Svg.Drawing;   // Color class lives here
using Aspose.Svg.Builder;   // optional – shows how to turn a Color into a CSS string

class Program
{
    static void Main()
    {
        // 1. Create an opaque red colour (RGB 255,0,0)
        Color red = new Color(255, 0, 0);

        // 2. (optional) Build a CSS colour string from the Color instance
        var builder = new ColorBuilder();
        builder.Color(red);          // set the colour
        string cssValue = builder.Build();

        // 3. Show the result
        Console.WriteLine($"CSS colour string: {cssValue}");
        // Output: CSS colour string: rgb(255,0,0)
    }
}
