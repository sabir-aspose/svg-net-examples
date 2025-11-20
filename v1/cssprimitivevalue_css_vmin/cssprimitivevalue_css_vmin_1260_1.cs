using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a style using vmin, e.g.:
        //    <rect style="font-size:10vmin;" .../>
        var doc = new Document("example.svg");

        // 2. Get the first <rect> element (any element works the same way)
        var rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Obtain the computed style declaration for the element
        CSSStyleDeclaration style = rect.Style;   // Style property is part of the DOM

        // 4. Get the CSS value object for the "font-size" property
        CSSPrimitiveValue fontSizeValue = style.GetPropertyCSSValue("font-size");

        // 5. Read the numeric part as a v‑min value
        int fontSizeInVMin = fontSizeValue.GetIntValue(CSSPrimitiveValue.CSS_VMIN);

        Console.WriteLine($"font-size = {fontSizeInVMin}vmin");
    }
}
