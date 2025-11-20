using System;
using Aspose.Svg.Drawing;   // Color lives here

class Program
{
    static void Main()
    {
        // Create a colour from HSL: 120° (green), 0.75 saturation, 0.4 lightness
        Color greenHsl = Color.FromHsl(120f, 0.75f, 0.4f);

        // Show the resulting RGBA string (e.g., "rgba(51,204,51,255)")
        Console.WriteLine("Created colour: " + greenHsl.ToString());

        // If you need the native System.Drawing.Color you can call ToNative()
        // System.Drawing.Color native = greenHsl.ToNative();   // requires Aspose.Svg.Dom.Css.RGBColor
    }
}
