using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG file (any file that contains a property with a list value)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Get the first element that has a style attribute.
        // (In a real scenario you would locate the element you need.)
        SvgElement element = doc.RootElement;

        // Retrieve the CSS style declaration for that element.
        // The ICSSStyleDeclaration interface provides GetPropertyCSSValue().
        ICSSStyleDeclaration style = element.GetStyle();

        // Ask for a property that is known to return a list value,
        // e.g., "font-family" or "stroke-dasharray".
        CSSValue cssValue = style.GetPropertyCSSValue("font-family");

        // The returned CSSValue may be a CSSValueList.
        if (cssValue is CSSValueList list)
        {
            // Obtain the ECMAScript (platform) type.
            Type platformType = list.GetPlatformType();

            Console.WriteLine($"The platform type of the CSSValueList is: {platformType.FullName}");
        }
        else
        {
            Console.WriteLine("The requested property is not a CSSValueList.");
        }
    }
}
