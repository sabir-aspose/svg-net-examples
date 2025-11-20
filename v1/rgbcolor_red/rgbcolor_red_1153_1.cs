using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;
using Aspose.Svg.Drawing;   // for Color

class Program
{
    static void Main()
    {
        // 1. Load an SVG (a tiny document with a red rectangle)
        const string svgContent = @"<svg width='100' height='100'>
                                      <rect width='100' height='100' fill='rgb(200,30,70)'/>
                                    </svg>";
        using var document = new SVGDocument();
        document.LoadSvg(svgContent);

        // 2. Get the first <rect> element
        var rect = (SVGRectElement)document.RootElement.GetElementsByTagName("rect")[0];

        // 3. The 'fill' style is stored as an RGBColor object
        var fillStyle = (RGBColor)rect.Style.GetPropertyValue("fill");

        // 4. Read the red component (CSSPrimitiveValue)
        CSSPrimitiveValue redComponent = fillStyle.Red;
        // The primitive value holds a float (0‑255).  Convert to byte for convenience.
        byte red = (byte)redComponent.FloatValue;

        Console.WriteLine($"Red component = {red}");   // → 200

        // 5. (Optional) Convert the whole RGBColor to a native System.Drawing.Color
        Color nativeColor = fillStyle.ToNative();
        Console.WriteLine($"Native color = {nativeColor}");
    }
}
