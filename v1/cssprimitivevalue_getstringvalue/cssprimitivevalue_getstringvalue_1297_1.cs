using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <text> element (any element that has a string‑type CSS property).
        var textElement = doc.RootElement.GetElementsByTagName("text")[0] as SVGTextElement;
        if (textElement == null) return;

        // 3. Obtain the computed style declaration for the element.
        CSSStyleDeclaration style = textElement.GetComputedStyle();

        // 4. Get the CSSPrimitiveValue for the "font-family" property.
        CSSPrimitiveValue fontFamilyValue = style.GetPropertyCSSValue("font-family") as CSSPrimitiveValue;

        // 5. Read the string value – this will succeed because "font-family" is a string.
        try
        {
            string fontFamily = fontFamilyValue.GetStringValue();
            Console.WriteLine($"font-family = \"{fontFamily}\"");
        }
        catch (DOMException ex)
        {
            Console.WriteLine($"The property does not contain a string value: {ex.Message}");
        }
    }
}
