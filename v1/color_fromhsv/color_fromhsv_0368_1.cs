using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a colour from HSV: hue=120° (green), sat=0.5, value=0.8
        Color hsvColor = Color.FromHsv(120f, 0.5f, 0.8f);

        // Show the colour as a readable string (RGBA format)
        Console.WriteLine("HSV → Color: " + hsvColor.ToString());
    }
}
