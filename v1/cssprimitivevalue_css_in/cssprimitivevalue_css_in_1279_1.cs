using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a length expressed in inches.
        //    <rect id="r1" width="3in" height="1in" style="stroke-width:0.5in"/>
        var doc = new SVGDocument("sample.svg");

        // 2. Get the rectangle element (or any element that has a length property).
        var rect = (SvgRectElement)doc.GetElementById("r1");

        // 3. Access its style declaration.
        CSSStyleDeclaration style = rect.Style;

        // 4. Retrieve the CSSPrimitiveValue for the "width" property.
        //    The value is a length, so its PrimitiveType will be CSSPrimitiveValue.CSS_IN, CSS_CM, etc.
        CSSPrimitiveValue widthValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("width");

        // 5. Verify that the primitive type is a length (optional).
        if (widthValue.PrimitiveType == CSSPrimitiveValue.CSS_IN)
        {
            // 6. Get the numeric value in inches.
            float widthInInches = widthValue.GetFloatValue(CSSPrimitiveValue.CSS_IN);
            Console.WriteLine($"Width = {widthInInches} in");
        }
        else
        {
            Console.WriteLine("The 'width' property is not expressed in inches.");
        }
    }
}
