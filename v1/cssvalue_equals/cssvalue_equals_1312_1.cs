using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SvgDocument("sample.svg");

        // 2. Grab the first <rect> element (any element works).
        var rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Obtain the computed CSS value of the "fill" property.
        //    The GetComputedStyle / GetPropertyValue calls are part of the
        //    Aspose.SVG DOM API and return a CSSValue object.
        CSSValue fillValue1 = rect.GetComputedStyle().GetPropertyValue("fill");
        CSSValue fillValue2 = rect.GetComputedStyle().GetPropertyValue("fill"); // same property again

        // 4. Compare the two values with Equals().
        bool equalViaMethod = fillValue1.Equals(fillValue2);

        // 5. The same comparison can be done with the overloaded == operator.
        bool equalViaOperator = fillValue1 == fillValue2;

        Console.WriteLine($"Equality using Equals():   {equalViaMethod}");
        Console.WriteLine($"Equality using == operator: {equalViaOperator}");
    }
}
