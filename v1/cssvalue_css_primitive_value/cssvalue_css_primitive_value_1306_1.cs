using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a very small SVG document in memory.
        const string svgContent = @"<svg width='100' height='100' style='stroke-width:4; stroke:#000;'>
                                        <circle cx='50' cy='50' r='40' fill='none'/>
                                    </svg>";

        // Load the SVG.
        SvgDocument doc = new SvgDocument();
        doc.LoadSvg(svgContent);

        // 2. Get the style declaration of the root <svg> element.
        //    The DOM API provides a CSSStyleDeclaration via the 'Style' property.
        CssStyleDeclaration style = doc.RootElement.Style;

        // 3. Obtain the CSSValue for the 'stroke-width' property.
        CSSValue cssValue = style.GetPropertyCSSValue("stroke-width");

        // 4. Verify that the value is a primitive value.
        if (cssValue.CSSValueType == CSSValue.CSS_PRIMITIVE_VALUE)
        {
            // 5. Cast to CSSPrimitiveValue to access primitive‑specific members.
            CSSPrimitiveValue primValue = (CSSPrimitiveValue)cssValue;

            // 6. Read the integer value (unit type 0 = default unit, e.g., user units).
            int strokeWidth = primValue.GetIntValue(0);

            Console.WriteLine($"stroke-width = {strokeWidth}");
        }
        else
        {
            Console.WriteLine("The CSS value is not a primitive value.");
        }
    }
}
