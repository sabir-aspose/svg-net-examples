using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element – it has a style we can inspect
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // Obtain the CSSStyleDeclaration for the element
        CSSStyleDeclaration style = rect.Style;

        // Get the CSS value object for the "stroke-width" property
        CSSPrimitiveValue strokeWidth = (CSSPrimitiveValue)style.GetPropertyCSSValue("stroke-width");

        // 1️⃣ Check that the value is expressed in pixels
        if (strokeWidth.PrimitiveType == CSSPrimitiveValue.CSS_PX)
        {
            // The value is a length in px – we can read it as a string
            string current = strokeWidth.GetStringValue();   // e.g. "2px"
            Console.WriteLine($"Current stroke‑width: {current}");

            // 2️⃣ Set a new pixel value (e.g., 5 px)
            strokeWidth.SetStringValue(CSSPrimitiveValue.CSS_PX, "5px");
            Console.WriteLine("stroke‑width changed to 5px");
        }

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
