using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file)
        SvgDocument doc = new SvgDocument("example.svg");

        // 2. Get the first <rect> element (any element that has a time‑based style)
        SvgElement rect = (SvgElement)doc.GetElementsByTagName("rect")[0];

        // 3. Obtain the style declaration of that element
        //    (CSSStyleDeclaration is part of the DOM; the method name is
        //     documented in the CSSPrimitiveValue description.)
        CSSStyleDeclaration style = rect.GetStyle();

        // 4. Get the CSSPrimitiveValue for the property we are interested in
        CSSPrimitiveValue duration = style.GetPropertyCSSValue("animation-duration");

        // 5. Verify that the value is expressed in milliseconds
        if (duration.PrimitiveType == CSSPrimitiveValue.CSS_MS)
        {
            // 6. Read the numeric part (float) in ms
            float ms = duration.GetFloatValue(CSSPrimitiveValue.CSS_MS);
            Console.WriteLine($"animation-duration = {ms} ms");
        }
        else
        {
            Console.WriteLine("The animation-duration is not expressed in ms.");
        }
    }
}
