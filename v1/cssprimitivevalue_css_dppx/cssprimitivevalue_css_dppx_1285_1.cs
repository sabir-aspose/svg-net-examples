using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class DppxDemo
{
    static void Main()
    {
        // 1. Load an SVG document.
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. Find the first <image> element (any element that may have image‑resolution).
        SvgElement image = (SvgElement)doc.GetElementsByTagName("image")[0];

        // 3. Get the computed style declaration for that element.
        CSSStyleDeclaration style = image.GetComputedStyle();

        // 4. Retrieve the CSS primitive value for the "image-resolution" property.
        //    (The property name is case‑insensitive.)
        CSSPrimitiveValue resolutionValue = style.GetPropertyCSSValue("image-resolution");

        // 5. Check whether the unit of the value is dppx.
        if (resolutionValue.PrimitiveType == CSSPrimitiveValue.CSS_DPPX)
        {
            // 6. The value is expressed in dppx – read the numeric part.
            //    GetFloatValue(unit) returns the number; we pass CSS_DPPX to keep the same unit.
            float dppx = resolutionValue.GetFloatValue(CSSPrimitiveValue.CSS_DPPX);
            Console.WriteLine($"Image resolution: {dppx} dppx");
        }
        else
        {
            Console.WriteLine("The image‑resolution property is not expressed in dppx.");
        }
    }
}
