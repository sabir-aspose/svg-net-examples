using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // CSSValueList lives here

class Program
{
    static void Main()
    {
        // Load an SVG that contains a stroke‑dasharray attribute
        var doc = new SVGDocument("sample.svg");

        // Get the first <path> element (any element that has a list‑type CSS property)
        var path = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // Obtain the computed CSS value for "stroke-dasharray"
        // The returned object is a CSSValue that can be cast to CSSValueList
        var cssValue = path.GetComputedStyle().GetPropertyCSSValue("stroke-dasharray");
        var dashArray = cssValue as CSSValueList;

        if (dashArray == null)
        {
            Console.WriteLine("The property is not a list.");
            return;
        }

        // ----- Using CSSValueList.Length -----
        Console.WriteLine($"Number of dash values: {dashArray.Length}");

        // Iterate through the list and print each numeric value
        for (int i = 0; i < dashArray.Length; i++)
        {
            // Each item is a CSSPrimitiveValue; we can read its float value
            var primitive = dashArray.Item(i) as CSSPrimitiveValue;
            float value = primitive.GetFloatValue(CSSPrimitiveValue.CSS_NUMBER);
            Console.WriteLine($"  dash[{i}] = {value}");
        }
    }
}
