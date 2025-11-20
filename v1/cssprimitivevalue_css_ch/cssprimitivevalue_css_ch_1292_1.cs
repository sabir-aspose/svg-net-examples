using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CssChDemo
{
    static void Main()
    {
        // 1. Create a tiny SVG document in‑memory.
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <text x='10' y='50' style='font-size:4ch; fill:black;'>Hello</text>
        </svg>";

        // Load the SVG from a string.
        using (SvgDocument doc = new SvgDocument())
        {
            doc.LoadSvg(svgContent);

            // 2. Get the first <text> element.
            SvgElement textElem = doc.RootElement.GetElementsByTagName("text")[0];

            // 3. Obtain the computed CSS style declaration.
            CSSStyleDeclaration style = textElem.GetComputedStyle();

            // 4. Get the CSSPrimitiveValue for the 'font-size' property.
            CSSPrimitiveValue fontSizeValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("font-size");

            // 5. Check whether the value uses the 'ch' unit.
            if (fontSizeValue.PrimitiveType == CSSPrimitiveValue.CSS_CH)
            {
                // The value is expressed in 'ch'. Retrieve its textual form.
                string raw = fontSizeValue.GetStringValue();   // returns "4ch"
                Console.WriteLine($"font-size uses 'ch' unit: {raw}");
            }
            else
            {
                Console.WriteLine("font-size is not expressed in 'ch' units.");
            }
        }
    }
}
