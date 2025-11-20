using System;
using Aspose.Svg.Drawing;   // Color class lives here

class Program
{
    static void Main()
    {
        // 0.0 = black, 1.0 = white, 0.5 = 50 % gray
        float grayLevel = 0.5f;

        // Create the gray color
        Color grayColor = Color.FromGray(grayLevel);

        // Show the RGBA representation (e.g. "rgba(128,128,128,255)")
        Console.WriteLine($"Gray color (level {grayLevel}): {grayColor}");
    }
}
