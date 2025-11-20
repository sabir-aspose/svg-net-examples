using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a rectangle with a stroke‑width style.
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element.
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // The style attribute is parsed into a CSSStyleDeclaration.
        CSSStyleDeclaration style = rect.Style;

        // Obtain the CSS value object for the "stroke-width" property.
        // (The method name is getPropertyCSSValue in the DOM; it is available in Aspose.SVG.)
        CSSValue cssVal = style.GetPropertyCSSValue("stroke-width");

        // The value is a CSSPrimitiveValue – we can cast it safely.
        var primitive = (CSSPrimitiveValue)cssVal;

        try
        {
            // Ask for the integer value in the unit type we want.
            // Here we use CSS_UNKNOWN (value 0) just to illustrate the call;
            // in real code you would use a proper unit constant such as CSS_PX.
            int width = primitive.GetIntValue(CSSPrimitiveValue.CSS_UNKNOWN);

            Console.WriteLine($"stroke‑width = {width}");
        }
        catch (Exception ex)   // DOMException is exposed as a generic Exception
        {
            Console.WriteLine($"Unable to read integer value: {ex.Message}");
        }
    }
}
