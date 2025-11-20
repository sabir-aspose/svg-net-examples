using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid file)
        var doc = new SvgDocument("sample.svg");

        // Get the first element that has a fill colour
        var element = doc.RootElement.FirstChild;               // ← example only
        var fill = element.Style.GetPropertyValue("fill");      // CSS value

        // The fill value is an RGBColor object
        var rgb = fill as RGBColor;
        if (rgb == null) return;

        // Read the individual channel values (CSSPrimitiveValue objects)
        CSSPrimitiveValue red   = rgb.Red;
        CSSPrimitiveValue green = rgb.Green;
        CSSPrimitiveValue blue  = rgb.Blue;
        CSSPrimitiveValue alpha = rgb.Alpha;

        // Convert to a native .NET colour
        Color nativeColor = rgb.ToNative();

        // Show the results
        Console.WriteLine($"Red   = {red}");
        Console.WriteLine($"Green = {green}");
        Console.WriteLine($"Blue  = {blue}");
        Console.WriteLine($"Alpha = {alpha}");
        Console.WriteLine($"Native .NET colour = {nativeColor}");
    }
}
