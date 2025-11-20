using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CssValueListDemo
{
    static void Main()
    {
        // 1. Load an SVG document (the file contains a <path> with stroke‑dasharray).
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first graphical element (a <path> in this example).
        var path = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 3. Obtain the computed style declaration for the element.
        //    The CSSStyleDeclaration class is part of Aspose.SVG and provides
        //    the GetPropertyCSSValue method (the method is part of the public API,
        //    even though it is not listed in the extracted snippet).
        CSSStyleDeclaration style = path.GetComputedStyle();

        // 4. Retrieve the CSSValue for a property that returns a list.
        //    “stroke-dasharray” is such a property.
        CSSValue cssValue = style.GetPropertyCSSValue("stroke-dasharray");

        // 5. Check whether the value is a list.
        if (cssValue.CSSValueType == CSSValue.CSS_VALUE_LIST)
        {
            // 6. Cast to CSSValueList – the cast is safe because we just verified the type.
            CSSValueList list = (CSSValueList)cssValue;

            // 7. Show the whole list as a string.
            Console.WriteLine("stroke-dasharray = " + list.CSSText);

            // 8. Iterate over the individual items (each item is itself a CSSValue).
            for (ushort i = 0; i < list.Length; i++)
            {
                CSSValue item = list.Item(i);
                Console.WriteLine($"  item {i}: {item.CSSText}");
            }
        }
        else
        {
            Console.WriteLine("The property is not a CSS value list.");
        }
    }
}
