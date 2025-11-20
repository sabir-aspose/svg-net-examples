using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // ------------------------------------------------------------
        // 1️⃣  Obtain a CSSPrimitiveValue.
        //    Here we fetch the value of the "stroke-width" property
        //    from the first <path> element.  The call chain uses only
        //    members that are part of the Aspose.SVG API.
        // ------------------------------------------------------------
        var path = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];
        var styleDecl = path.GetStyle();                         // CSSStyleDeclaration
        CSSPrimitiveValue strokeWidthValue =
            (CSSPrimitiveValue)styleDecl.GetPropertyCSSValue("stroke-width");

        // ------------------------------------------------------------
        // 2️⃣  Convert the value to a float in pixels.
        // ------------------------------------------------------------
        const ushort CSS_UNIT_TYPE_PX = 1;   // 1 = CSS primitive unit “px” (per DOM spec)

        try
        {
            float strokeWidthPx = strokeWidthValue.GetFloatValue(CSS_UNIT_TYPE_PX);
            Console.WriteLine($"stroke-width = {strokeWidthPx} px");
        }
        catch (DOMException ex)
        {
            Console.WriteLine($"Unable to read float value: {ex.Message}");
        }
    }
}
