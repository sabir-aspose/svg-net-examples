using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a style with a URI value.
        // (The file is only an illustration – any SVG with a URI‑based style works.)
        var doc = new SvgDocument("example.svg");

        // Get the first element that has a style attribute.
        // In this example the element has: style="fill:url(#myGradient)"
        var element = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // The style information is exposed through the `Style` property.
        CSSStyleDeclaration style = element.Style;

        // Retrieve the CSS value for the "fill" property.
        // The returned object is a CSSValue that, for a URI, is actually a CSSPrimitiveValue.
        CSSValue cssValue = style.GetPropertyCSSValue("fill");
        var primitive = cssValue as CSSPrimitiveValue;

        if (primitive != null &&
            primitive.PrimitiveType == CSSPrimitiveValue.CSS_URI)          // <-- constant we are interested in
        {
            // The value is a URI – obtain the string representation.
            string uri = primitive.GetStringValue();                     // e.g. "url(#myGradient)"
            Console.WriteLine($"Fill URI: {uri}");
        }
        else
        {
            Console.WriteLine("The 'fill' property is not a URI value.");
        }
    }
}
