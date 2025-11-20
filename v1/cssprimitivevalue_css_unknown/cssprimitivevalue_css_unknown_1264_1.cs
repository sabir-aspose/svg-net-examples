using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains an unknown CSS value
        var doc = new SVGDocument("unknown-value.svg");

        // Get the <rect> element and its style declaration
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];
        CSSStyleDeclaration style = rect.Style;

        // Obtain the CSSValue for the custom property "--my‑prop"
        CSSValue cssVal = style.GetPropertyCSSValue("--my-prop");

        // Cast to CSSPrimitiveValue (the value is primitive)
        CSSPrimitiveValue prim = (CSSPrimitiveValue)cssVal;

        // Check whether the parser could recognise the value
        if (prim.PrimitiveType == CSSPrimitiveValue.CSS_UNKNOWN)
        {
            // The value is unknown – fall back to the raw text
            string raw = cssVal.CssText;   // cssText is defined on CSSValue
            Console.WriteLine($"Unknown CSS value: {raw}");
        }
        else
        {
            // Known value – you can use the typed getters
            Console.WriteLine($"Known value, type = {prim.PrimitiveType}");
        }
    }
}
