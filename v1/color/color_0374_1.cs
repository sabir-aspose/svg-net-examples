using System;
using Aspose.Svg.Drawing;          // Color class
using Aspose.Svg.Dom.Css;          // RGBColor (optional, shows ToNative)

class Program
{
    static void Main()
    {
        // 1. Create a solid red colour (opaque)
        Color red = Color.FromRgb(255, 0, 0);

        // 2. Create a semi‑transparent blue colour
        Color semiBlue = Color.FromRgba(0, 0, 255, 128);

        // 3. Show the colours as strings
        Console.WriteLine("Red   : " + red.ToString());        // rgba(255,0,0,255)
        Console.WriteLine("Blue  : " + semiBlue.ToString());   // rgba(0,0,255,128)

        // 4. Get the packed ARGB integer (useful for interop)
        Console.WriteLine("Red int   : 0x{0:X8}", red.ToInt());
        Console.WriteLine("Blue int  : 0x{0:X8}", semiBlue.ToInt());

        // 5. (Optional) Convert an RGBColor from a CSS value to a native Color
        //    Assume we have an RGBColor instance named cssColor
        // RGBColor cssColor = ...;
        // Color native = cssColor.ToNative();
    }
}
