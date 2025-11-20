using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a style with an "em" unit.
        //    (You can replace the string with a file path if you prefer.)
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <text id='msg' x='10' y='50' style='font-size:1.5em; fill:black;'>Hello</text>
        </svg>";

        // Parse the SVG from the string.
        SvgDocument doc = new SvgDocument();
        doc.LoadSvg(svgContent);

        // 2. Get the <text> element by its id.
        SvgElement textElem = doc.GetElementById("msg");
        if (textElem == null) return;

        // 3. Access the computed style declaration.
        CSSStyleDeclaration style = textElem.GetComputedStyle();

        // 4. Obtain the CSSPrimitiveValue for the "font-size" property.
        CSSValue fontSizeValue = style.GetPropertyCSSValue("font-size");
        if (fontSizeValue == null) return;

        // 5. Cast to CSSPrimitiveValue (the value is a primitive).
        CSSPrimitiveValue prim = (CSSPrimitiveValue)fontSizeValue;

        // 6. Read the numeric part expressed in "ems".
        //    The constant CSS_EMS is defined in CSSPrimitiveValue.
        float fontSizeInEms = prim.GetFloatValue(CSSPrimitiveValue.CSS_EMS);

        Console.WriteLine($"font-size = {fontSizeInEms} em");
        // Expected output: font-size = 1.5 em
    }
}
