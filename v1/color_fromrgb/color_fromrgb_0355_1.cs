using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a pure red color (R=255, G=0, B=0)
        Color red = Color.FromRgb(255, 0, 0);

        // Show the internal representation
        Console.WriteLine("Red color: " + red.ToString());   // e.g. "rgba(255,0,0,255)"
        Console.WriteLine("RGB string: " + red.ToRgbString()); // "rgb(255,0,0)"
    }
}
