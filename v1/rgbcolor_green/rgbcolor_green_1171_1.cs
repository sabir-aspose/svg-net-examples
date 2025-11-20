using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;
using Aspose.Svg.Drawing;   // for Color

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document
        var doc = new SVGDocument();
        doc.Load("sample.svg");               // <-- your SVG file

        // 2. Get the first graphical element (e.g., a <rect>)
        var element = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;

        // 3. Obtain the computed style for the element
        var style = element.GetComputedStyle();

        // 4. The "fill" property is an RGB colour – cast it to RGBColor
        var fillColor = style.GetPropertyValue("fill") as RGBColor;
        if (fillColor == null)
        {
            Console.WriteLine("Fill is not an RGB colour.");
            return;
        }

        // 5. Read the green component via the Green property
        CSSPrimitiveValue greenComponent = fillColor.Green;

        // 6. Convert the whole colour to a native Aspose.Svg.Drawing.Color
        Color native = fillColor.ToNative();

        // 7. Show the results
        Console.WriteLine($"Green component (CSSPrimitiveValue): {greenComponent}");
        Console.WriteLine($"Full colour (native): {native.ToString()}");
    }
}
