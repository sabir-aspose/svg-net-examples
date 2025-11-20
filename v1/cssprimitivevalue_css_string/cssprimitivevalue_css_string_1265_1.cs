using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CssStringDemo
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <text> element (any element that can have a CSS style)
        var textNode = doc.RootElement.GetElementsByTagName("text")[0] as SVGElement;
        if (textNode == null) return;

        // 3. Get the computed style declaration for the element
        CSSStyleDeclaration style = textNode.GetComputedStyle();

        // 4. Obtain the CSS value for the "font-family" property
        CSSPrimitiveValue fontFamilyValue = style.GetPropertyCSSValue("font-family") as CSSPrimitiveValue;
        if (fontFamilyValue == null) return;

        // 5. Check that the primitive type is a string
        if (fontFamilyValue.PrimitiveType == CSSPrimitiveValue.CSS_STRING)
        {
            // 6. Read the current string value
            string currentFont = fontFamilyValue.GetStringValue();
            Console.WriteLine($"Current font-family: {currentFont}");

            // 7. Change the font-family to a different string
            fontFamilyValue.SetStringValue(CSSPrimitiveValue.CSS_STRING, "Arial");
        }

        // 8. Save the modified SVG
        doc.Save("output.svg");
    }
}
