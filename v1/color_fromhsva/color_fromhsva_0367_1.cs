using System;
using Aspose.Svg.Drawing;   // Color lives here

class Program
{
    static void Main()
    {
        // Create a semi‑transparent orange using HSVA:
        // hue = 30° (orange), saturation = 1.0, value = 1.0, alpha = 0.5 (50% opacity)
        Color orange = Color.FromHsva(30f, 1f, 1f, 0.5f);

        // Show the resulting RGBA string
        Console.WriteLine("HSVA → RGBA: " + orange.ToString());

        // If you need the native System.Drawing.Color you can cast:
        // System.Drawing.Color native = orange.ToNative();   // not shown here
    }
}
