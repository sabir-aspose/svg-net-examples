using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the first <text> element (any element that has a style we can change)
        var textElement = (SvgTextElement)doc.RootElement.GetElementsByTagName("text")[0];

        // Obtain the CSSStyleDeclaration for the element
        CSSStyleDeclaration style = textElement.Style;

        // Get the CSSPrimitiveValue that represents the "font-family" property
        // (the property must already exist or be created first)
        CSSPrimitiveValue fontFamilyValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("font-family");

        // Change the font family to "Arial" using SetStringValue
        try
        {
            fontFamilyValue.SetStringValue(CSSPrimitiveValue.CSS_STRING, "Arial");
            Console.WriteLine("New font‑family: " + fontFamilyValue.GetStringValue());
        }
        catch (DOMException ex)
        {
            Console.WriteLine("Unable to set value: " + ex.Message);
        }

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
