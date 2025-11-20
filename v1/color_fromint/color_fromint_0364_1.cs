using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace

class Program
{
    static void Main()
    {
        // ARGB = 0xFF (opaque) , 0x11 (red) , 0x22 (green) , 0x33 (blue)
        int argb = unchecked((int)0xFF112233);

        // Create a Color from the packed int
        Color color = Color.FromInt(argb);

        // Show the components as a readable string
        Console.WriteLine("Created color : " + color.ToString());

        // Verify round‑trip: encode back to int and print
        int roundTrip = color.ToInt();
        Console.WriteLine($"Round‑trip int : 0x{roundTrip:X8}");
    }
}
