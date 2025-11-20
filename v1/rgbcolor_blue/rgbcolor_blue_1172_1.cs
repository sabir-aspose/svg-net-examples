using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;
using Aspose.Svg.Drawing;   // for Color

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a rectangle with a fill colour.
        var doc = new SVGDocument("sample.svg");   // sample.svg must exist

        // 2. Get the first <rect> element.
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Obtain the computed style for the "fill" property.
        //    The style value is an instance of CSSPrimitiveValue.
        CSSPrimitiveValue fillValue = rect.Style.GetPropertyValue("fill");

        // 4. Cast the primitive value to RGBColor – it represents an rgb(...) colour.
        var rgbColor = (RGBColor)fillValue;

        // 5. Read the blue component.
        CSSPrimitiveValue blueComponent = rgbColor.Blue;

        // 6. The blue component itself is a CSSPrimitiveValue; its numeric value
        //    can be obtained via the ToString() representation (e.g., "128").
        Console.WriteLine($"Blue component (as string): {blueComponent.ToString()}");

        // 7. If you need a native Aspose.Svg.Drawing.Color object:
        Color nativeColor = rgbColor.ToNative();   // converts the whole RGB colour
        Console.WriteLine($"Native colour: {nativeColor.ToString()}");
    }
}
