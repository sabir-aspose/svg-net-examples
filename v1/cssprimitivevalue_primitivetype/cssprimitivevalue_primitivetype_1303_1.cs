using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // CSS* classes live here

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (any element that has a style)
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // Obtain the computed style declaration for the element
        CSSStyleDeclaration style = rect.GetComputedStyle();

        // Retrieve the CSS value for the "stroke-width" property
        CSSValue cssVal = style.GetPropertyCSSValue("stroke-width");

        // Cast the generic CSSValue to a CSSPrimitiveValue
        CSSPrimitiveValue prim = (CSSPrimitiveValue)cssVal;

        // ---- 1️⃣  Inspect the primitive type ---------------------------------
        ushort type = prim.PrimitiveType;   // <-- the property we are interested in
        Console.WriteLine($"Primitive type code: {type}");

        // ---- 2️⃣  Use the type to decide how to read the value ----------------
        // (The actual numeric constants are defined by the library; here we just
        //  demonstrate the typical pattern.)
        const ushort CSS_PRIMITIVE_NUMBER = 1;   // example constant
        const ushort CSS_PRIMITIVE_STRING = 2;   // example constant

        if (type == CSS_PRIMITIVE_NUMBER)
        {
            // Lengths are stored as numbers; ask for the value in user units (px)
            int width = prim.GetIntValue(CSSValue.CSS_PRIMITIVE_VALUE);
            Console.WriteLine($"stroke‑width = {width} (int)");
        }
        else if (type == CSS_PRIMITIVE_STRING)
        {
            string txt = prim.GetStringValue();
            Console.WriteLine($"stroke‑width = \"{txt}\" (string)");
        }
    }
}
