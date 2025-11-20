using System;
using Aspose.Svg.Drawing;          // Resolution, Unit

class Program
{
    static void Main()
    {
        // 1. Create two resolutions – 96 dpi and 300 dpi
        Resolution resDpi  = Unit.FromDotsPerInch(96);   // explicit factory
        Resolution resDpi2 = 300;                        // implicit conversion (double → Resolution)

        // 2. Add them (result is a new Resolution)
        Resolution sum = resDpi + resDpi2;

        // 3. Compare values
        bool higher = resDpi2 > resDpi;

        // 4. Show the values (default unit is DPI)
        Console.WriteLine($"resDpi  = {resDpi.GetValue()} dpi");
        Console.WriteLine($"resDpi2 = {resDpi2.GetValue()} dpi");
        Console.WriteLine($"sum     = {sum.GetValue()} dpi");
        Console.WriteLine($"resDpi2 > resDpi ? {higher}");
    }
}
