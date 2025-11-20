using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // 3. Get the style declaration of that element
        CSSStyleDeclaration style = rect.Style;

        // 4. Obtain the CSSPrimitiveValue for the "fill" property
        CSSPrimitiveValue fillValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("fill");

        // 5. Show the original value (if it exists)
        try
        {
            Console.WriteLine("Original fill: " + fillValue.GetStringValue());
        }
        catch (DOMException) { /* property may be a different type – ignore */ }

        // 6. Set a new string value – the CSS string type for a colour is 0 (CSSPrimitiveValue.CSS_ATTR)
        // The constant for a string type is defined by the DOM spec; Aspose.SVG uses the same numeric value.
        const ushort CSS_STRING = 0;   // “CSS_STRING” – see the API docs for exact constant name
        fillValue.SetStringValue(CSS_STRING, "red");

        // 7. Verify the change
        Console.WriteLine("New fill: " + fillValue.GetStringValue());

        // 8. (Optional) Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
