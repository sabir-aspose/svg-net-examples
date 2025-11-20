using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a style with a dimension‑less number.
        // Example SVG content:
        // <svg width="100" height="100">
        //   <rect id="r1" width="50" height="50" style="stroke-width:2; opacity:0.75;" />
        // </svg>
        var svgDoc = new SVGDocument("example.svg");

        // Get the rectangle element.
        var rect = (SVGRectElement)svgDoc.GetElementById("r1");

        // Obtain the CSSStyleDeclaration for the element’s inline style.
        CSSStyleDeclaration style = rect.Style;

        // Retrieve the CSS value for the “opacity” property.
        // The value is a number without a unit → CSS_DIMENSION.
        CSSPrimitiveValue opacityValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("opacity");

        // Verify the primitive type.
        if (opacityValue.PrimitiveType == CSSPrimitiveValue.CSS_DIMENSION)
        {
            // Read the numeric value (0.75 in this case).
            float opacity = opacityValue.GetFloatValue();
            Console.WriteLine($"Opacity (CSS_DIMENSION) = {opacity}");
        }
        else
        {
            Console.WriteLine("The property is not a CSS_DIMENSION value.");
        }
    }
}
