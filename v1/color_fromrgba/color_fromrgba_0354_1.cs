using System;
using Aspose.Svg.Drawing;   // Color class lives in this namespace

class Program
{
    static void Main()
    {
        // Create a semi‑transparent steel‑blue color:
        //   red = 70, green = 130, blue = 180, alpha = 200
        Color myColor = Color.FromRgba(70, 130, 180, 200);

        // Show the color’s RGBA representation
        Console.WriteLine("Created color: " + myColor.ToString());
    }
}
