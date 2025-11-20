using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        SvgDocument doc = new SvgDocument("input.svg");

        // Get the first <rect> element (or any element you want to resize)
        SvgElement rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Obtain the CSSStyleDeclaration for the element
        CSSStyleDeclaration style = rect.Style;

        // Get the CSS value object for the "width" property (creates it if missing)
        CSSPrimitiveValue widthValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("width");

        // Set the width to 30 % of the viewport width → "30vw"
        widthValue.SetStringValue(CSSPrimitiveValue.CSS_VW, "30");

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Width set to 30vw and saved to output.svg");
    }
}
