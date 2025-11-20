using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create a base color – opaque teal (ARGB = 0xFF008080)
        Color baseColor = Color.FromUint(0xFF008080);

        // 2. Change its hue to 120° (green) while keeping other components
        Color greenish = baseColor.WithHue(120f);

        // 3. Show the result
        Console.WriteLine("Base color   : " + baseColor.ToString());
        Console.WriteLine("WithHue(120) : " + greenish.ToString());
    }
}
