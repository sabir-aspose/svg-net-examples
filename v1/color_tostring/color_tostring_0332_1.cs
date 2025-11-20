using System;
using Aspose.Svg.Drawing;   // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a color – you can also use Color.FromString("rgba(0,128,255,0.5)")
        Color myColor = Color.FromRgba(0, 128, 255, 128); // semi‑transparent blue

        // Get the textual representation of the RGBA components
        string rgbaText = myColor.ToString();

        // Show the result
        Console.WriteLine("Color as RGBA string: " + rgbaText);
    }
}
