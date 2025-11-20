using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CssPrimitiveValueDemo
{
    static void Main()
    {
        // 1. Load a simple SVG document (inline string for brevity)
        const string svgXml = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <text id='msg' x='10' y='50' style='font-family:Arial; font-size:20px;'>
                Hello
            </text>
        </svg>";

        // Parse the SVG
        var document = new SVGDocument();
        document.LoadSvg(svgXml);

        // 2. Find the <text> element
        var textElement = (SvgTextElement)document.GetElementById("msg");

        // 3. Get the CSSStyleDeclaration for the element's "style" attribute
        CSSStyleDeclaration styleDecl = textElement.Style;

        // 4. Obtain the CSSPrimitiveValue for the "font-family" property
        CSSPrimitiveValue fontFamilyValue = (CSSPrimitiveValue)styleDecl.GetPropertyCSSValue("font-family");

        // 5. Check the primitive type – we expect a string (CSS_STRING)
        if (fontFamilyValue.PrimitiveType == CSSPrimitiveValue.CSS_STRING)
        {
            // Read the current string value
            string currentFamily = fontFamilyValue.GetStringValue();
            Console.WriteLine($"Current font-family: {currentFamily}");

            // Change it to a different family
            fontFamilyValue.SetStringValue(CSSPrimitiveValue.CSS_STRING, "Courier New");
        }

        // 6. Save the modified SVG (optional)
        document.Save("modified.svg");
    }
}
