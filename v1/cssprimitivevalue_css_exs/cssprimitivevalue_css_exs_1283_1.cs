using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG that contains a style using the “ex” unit.
        const string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                                      <text x='10' y='20' style='font-size:2ex'>Hello</text>
                                    </svg>";

        // Parse the SVG from a string.
        var document = new SvgDocument();
        document.LoadSvg(svgContent);

        // 2. Get the <text> element.
        var textElement = (SvgTextElement)document.RootElement.GetElementsByTagName("text")[0];

        // 3. Obtain the computed CSS style declaration for the element.
        CSSStyleDeclaration styleDecl = textElement.GetComputedStyle();

        // 4. Get the CSSValue for the “font-size” property.
        CSSValue cssValue = styleDecl.GetPropertyCSSValue("font-size");

        // 5. Cast the CSSValue to CSSPrimitiveValue (it is a primitive value).
        CSSPrimitiveValue primitive = (CSSPrimitiveValue)cssValue;

        // 6. Verify that the primitive type is “ex”.
        if (primitive.PrimitiveType == CSSPrimitiveValue.CSS_EXS)
        {
            // 7. Retrieve the numeric part (float) of the length.
            float exValue = primitive.GetFloatValue(CSSPrimitiveValue.CSS_EXS);
            Console.WriteLine($"font-size = {exValue}ex");
        }
        else
        {
            Console.WriteLine("The font-size is not expressed in ex units.");
        }
    }
}
