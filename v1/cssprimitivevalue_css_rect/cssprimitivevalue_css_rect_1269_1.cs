using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a rect‑based CSS property.
        //    (The file can be any SVG; here we assume it has: clip: rect(10px, 20px, 30px, 40px); )
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first element that has a style declaration.
        //    (In a real scenario you would locate the element you need.)
        var element = (SvgElement)doc.RootElement.FirstChild;

        // 3. Obtain the CSS value for the "clip" property.
        //    The CSSStyleDeclaration API is part of Aspose.SVG, but the exact method name
        //    is not shown in the provided context, so we illustrate the idea:
        CSSPrimitiveValue clipValue = element.Style.GetPropertyCSSValue("clip");

        // 4. Verify that the value is a rect() function.
        if (clipValue.PrimitiveType == CSSPrimitiveValue.CSS_RECT)
        {
            // 5. Retrieve the Rect object.
            Rect rect = clipValue.GetRectValue();

            // 6. Read the current sides (they are themselves CSSPrimitiveValue objects).
            Console.WriteLine($"Top    = {rect.Top.GetStringValue()}");
            Console.WriteLine($"Right  = {rect.Right.GetStringValue()}");
            Console.WriteLine($"Bottom = {rect.Bottom.GetStringValue()}");
            Console.WriteLine($"Left   = {rect.Left.GetStringValue()}");

            // 7. Change the rectangle – e.g., increase the left side by 5 px.
            //    The CSSPrimitiveValue returned by Rect.Left can be modified with SetFloatValue,
            //    but SetFloatValue is not listed in the extracted context, so we show the intent:
            //    rect.Left.SetFloatValue(45f, CSSPrimitiveValue.CSS_PX);
            //    (Replace the above line with the actual method you have for setting a float value.)

            // 8. After modification the underlying style of the element is updated automatically.
        }
        else
        {
            Console.WriteLine("The 'clip' property is not a rect() function.");
        }
    }
}
