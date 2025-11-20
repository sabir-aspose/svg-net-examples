using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a styled <rect>
        var doc = new SVGDocument("sample.svg");   // <-- your SVG file

        // Grab the first <rect> element (any element works)
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Get the computed style declaration for the element
        CSSStyleDeclaration style = rect.GetComputedStyle();

        // Obtain the CSS value for the "fill" property
        CSSValue fillValue = style.GetPropertyCSSValue("fill");

        // The value is a CSSPrimitiveValue – cast it
        var primitive = (CSSPrimitiveValue)fillValue;

        // Check that the primitive type is an identifier
        if (primitive.PrimitiveType == CSSPrimitiveValue.CSS_IDENT)
        {
            // Retrieve the identifier string (e.g., "red", "none", "currentColor")
            string identifier = primitive.GetStringValue();
            Console.WriteLine($"fill identifier = {identifier}");
        }
        else
        {
            Console.WriteLine("The fill property is not an identifier.");
        }
    }
}
