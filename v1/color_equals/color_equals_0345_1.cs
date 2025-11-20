using System;
using Aspose.Svg.Drawing;          // Color class
using Aspose.Svg.Dom.Css;          // RGBColor class (used to build a Color)

class Program
{
    static void Main()
    {
        // Build two identical colors (red = 255, green = 0, blue = 0, alpha = 255)
        var rgb1 = new RGBColor
        {
            Red   = new CSSPrimitiveValue(255),
            Green = new CSSPrimitiveValue(0),
            Blue  = new CSSPrimitiveValue(0),
            Alpha = new CSSPrimitiveValue(255)
        };

        var rgb2 = new RGBColor
        {
            Red   = new CSSPrimitiveValue(255),
            Green = new CSSPrimitiveValue(0),
            Blue  = new CSSPrimitiveValue(0),
            Alpha = new CSSPrimitiveValue(255)
        };

        // Convert the CSS colors to Aspose.Svg.Drawing.Color objects
        Color colorA = rgb1.ToNative();   // returns a System.Drawing.Color, which is compatible
        Color colorB = rgb2.ToNative();

        // Use Color.Equals to compare them
        bool areEqual = colorA.Equals(colorB);

        Console.WriteLine($"The two colors are equal: {areEqual}");
        // Output: The two colors are equal: True
    }
}
