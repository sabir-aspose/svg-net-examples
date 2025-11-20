using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;
using Aspose.Svg.Drawing;   // for Color

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first <rect> element (any element that has a fill colour)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;
        if (rect == null) return;

        // 3. Obtain the computed style for the "fill" property
        //    The style value is an RGBColor instance.
        CSSPrimitiveValue fillValue = rect.GetComputedStyle().GetPropertyValue("fill") as CSSPrimitiveValue;
        var rgbColor = fillValue?.GetRGBColor();   // extension provided by Aspose.SVG

        if (rgbColor == null) return;

        // 4. Read the alpha component (CSSPrimitiveValue)
        CSSPrimitiveValue alphaValue = rgbColor.Alpha;
        // The primitive holds a numeric value; we can get it as a double.
        double alpha = alphaValue.GetFloatValue();   // 0‑255

        // 5. Convert the whole colour to the native Color object (includes A,R,G,B)
        Color native = rgbColor.ToNative();

        Console.WriteLine($"Fill colour = {native.ToString()}");
        Console.WriteLine($"Alpha component (0‑255) = {alpha}");
    }
}
