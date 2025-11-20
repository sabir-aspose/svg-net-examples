using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class DpcmDemo
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // 3. Get the computed style declaration of the element
        CSSStyleDeclaration style = rect.GetComputedStyle();

        // 4. Obtain the CSSPrimitiveValue for the "stroke-width" property
        CSSPrimitiveValue strokeWidth = (CSSPrimitiveValue)style.GetPropertyCSSValue("stroke-width");

        // 5. Check whether the unit is dots‑per‑centimeter (dpcm)
        if (strokeWidth.PrimitiveType == CSSPrimitiveValue.CSS_DPCM)
        {
            // 6. The value is expressed in dpcm – retrieve the textual representation
            string raw = strokeWidth.GetStringValue();   // e.g. "2.5dpcm"
            Console.WriteLine($"stroke-width is {raw} (dpcm)");
        }
        else
        {
            Console.WriteLine("stroke-width is not expressed in dpcm.");
        }
    }
}
