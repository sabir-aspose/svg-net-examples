using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <rect> element (any element that has a numeric CSS property)
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Obtain the CSSStyleDeclaration for the element
        CSSStyleDeclaration style = rect.Style;

        // 4. Get the CSSPrimitiveValue that represents the "stroke-width" property
        //    (the value is initially something like "2px")
        CSSPrimitiveValue strokeWidth = (CSSPrimitiveValue)style.GetPropertyCSSValue("stroke-width");

        // 5. Change the value to 5.0 px
        //    Unit constants are defined in the CSSPrimitiveValue class – here we use
        //    the constant for “px”.  The constant value is 1 (as defined by the spec).
        const ushort CSS_UNIT_PX = 1;   // Aspose.Svg.Dom.Css.CSSPrimitiveValue.CSS_UNIT_PX
        strokeWidth.SetFloatValue(CSS_UNIT_PX, 5.0f);

        // 6. (Optional) Verify the change
        float newWidth = strokeWidth.GetFloatValue(CSS_UNIT_PX);
        Console.WriteLine($"New stroke‑width = {newWidth}px");

        // 7. Save the modified SVG
        doc.Save("output.svg");
    }
}
