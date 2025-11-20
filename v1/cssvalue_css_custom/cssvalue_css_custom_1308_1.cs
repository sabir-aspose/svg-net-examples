using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a custom CSS property, e.g.
        // <rect id="r1" style="my‑custom‑prop: 42px;" .../>
        var doc = new SvgDocument("input.svg");

        // Find the element that has the custom property
        var rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Get the style declaration of the element
        CSSStyleDeclaration style = rect.Style;

        // Retrieve the CSSValue for the custom property
        CSSValue customValue = style.GetPropertyCSSValue("my-custom-prop");

        // Check whether the value is reported as a custom value
        if (customValue.CSSValueType == CSSValue.CSS_CUSTOM)
        {
            Console.WriteLine("Custom CSS value found:");
            Console.WriteLine($"  Property : my-custom-prop");
            Console.WriteLine($"  CSSText  : {customValue.CSSText}");
        }
        else
        {
            Console.WriteLine("The property is not a custom CSS value.");
        }
    }
}
