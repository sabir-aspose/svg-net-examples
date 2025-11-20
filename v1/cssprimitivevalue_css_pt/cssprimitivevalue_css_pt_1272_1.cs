using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CssPtDemo
{
    static void Main()
    {
        // 1. Load a simple SVG document (inline XML for brevity)
        const string svgXml = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <text id='msg' x='10' y='50' style='font-size:12pt; fill:#000;'>Hello</text>
        </svg>";
        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgXml);

            // 2. Find the <text> element we want to modify
            var textElement = (SvgTextElement)document.GetElementById("msg");

            // 3. Get the CSSStyleDeclaration for the element's inline style
            CSSStyleDeclaration style = textElement.Style;

            // 4. Obtain the CSSPrimitiveValue for the 'font-size' property
            CSSPrimitiveValue fontSizeValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("font-size");

            // 5. Show the current primitive type (for debugging)
            Console.WriteLine($"Current PrimitiveType: {fontSizeValue.PrimitiveType}");

            // 6. Change the font‑size to 18 points.
            //    If your version defines CSS_PT, replace CSS_STRING with CSS_PT.
            //    The SetStringValue method expects the unit constant and the raw string.
            fontSizeValue.SetStringValue(CSSPrimitiveValue.CSS_STRING, "18pt");

            // 7. Verify the change
            string newValue = fontSizeValue.GetStringValue();
            Console.WriteLine($"New font-size value: {newValue}");

            // 8. (Optional) Save the modified SVG to a file
            document.Save("modified.svg");
        }
    }
}
