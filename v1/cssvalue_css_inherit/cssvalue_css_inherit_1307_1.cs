using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a <rect> without an explicit fill.
        //    The rectangle will inherit the fill from its parent (the <svg> element).
        var doc = new SvgDocument("sample.svg");   // sample.svg must exist

        // 2. Get the first <rect> element.
        var rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Obtain the CSSStyleDeclaration for the rectangle.
        CSSStyleDeclaration style = rect.Style;

        // 4. Retrieve the CSSValue that represents the "fill" property.
        //    (If the property is not set on the element, the value comes from inheritance.)
        CSSValue fillValue = style.GetPropertyCSSValue("fill");

        // 5. Check whether the value is the inherited keyword.
        if (fillValue.CSSValueType == CSSValue.CSS_INHERIT)
        {
            Console.WriteLine("The 'fill' property is inherited.");
            Console.WriteLine($"CSSText = \"{fillValue.CSSText}\"");   // will print: inherit
        }
        else
        {
            Console.WriteLine($"The 'fill' property is explicit: {fillValue.CSSText}");
        }

        // 6. (Optional) Override the inherited value with an explicit one.
        //    Setting CSSText to a concrete colour replaces the inherited keyword.
        fillValue.CSSText = "#ff0000";   // red
        Console.WriteLine($"New fill value: {fillValue.CSSText}");
    }
}
