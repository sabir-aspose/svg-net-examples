using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace with your own path)
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <rect> element
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // 3. Obtain the CSSStyleDeclaration for the element
        CSSStyleDeclaration style = rect.Style;

        // 4. Get the CSS value for the "fill" property as a CSSPrimitiveValue
        CSSValue fillValue = style.GetPropertyCSSValue("fill");
        var primitive = (CSSPrimitiveValue)fillValue;

        // 5. Verify that the primitive type is a string
        if (primitive.PrimitiveType == CSSPrimitiveValue.CSS_STRING)
        {
            // 6. Read the current string value (e.g., "red")
            string currentFill = primitive.GetStringValue();
            Console.WriteLine($"Current fill: {currentFill}");

            // 7. Change the fill colour to "blue" using CSS_STRING constant
            primitive.SetStringValue(CSSPrimitiveValue.CSS_STRING, "blue");
        }

        // 8. Save the modified SVG
        doc.Save("output.svg");
    }
}
