using System;
using Aspose.Svg.Drawing;   // contains Unit, Time, etc.

class Program
{
    static void Main()
    {
        // 1. Create a Time value of 1500 ms (1.5 seconds)
        Time animationDelay = Unit.FromMilliseconds(1500);

        // 2. Use the Time object – for demonstration we just print its type
        Console.WriteLine($"Created a Time object: {animationDelay.GetType().Name}");

        // (In a real scenario you would assign `animationDelay` to an SVG
        //  animation property such as <animate begin="...">.)
    }
}
