using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a numeric style value.
        // <svg><rect id="r1" width="100" height="50" style="stroke-width:2"/></svg>
        var doc = new SVGDocument(@"sample.svg");

        // Find the element whose style we want to inspect.
        var rect = doc.GetElementById("r1") as SVGRectElement;
        if (rect == null) return;

        // Get the computed style declaration for the element.
        CSSStyleDeclaration style = rect.GetComputedStyle();

        // Obtain the CSS value for the "stroke-width" property.
        CSSValue cssVal = style.GetPropertyCSSValue("stroke-width");

        // Cast to CSSPrimitiveValue – it represents a single primitive value.
        var prim = cssVal as CSSPrimitiveValue;
        if (prim == null) return;

        // Check that the primitive type is a plain number.
        if (prim.PrimitiveType == CSSPrimitiveValue.CSS_NUMBER)
        {
            // Retrieve the numeric value (float) of the property.
            float strokeWidth = prim.GetFloatValue();
            Console.WriteLine($"stroke-width = {strokeWidth}");
        }
        else
        {
            Console.WriteLine("The value is not a CSS_NUMBER.");
        }
    }
}
