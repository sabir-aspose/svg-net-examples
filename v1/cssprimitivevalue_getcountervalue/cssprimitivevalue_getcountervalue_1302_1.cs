using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that uses a CSS counter (e.g., <text style="counter-reset:section 0;">)
        var doc = new SVGDocument("counter-example.svg");

        // 2. Get the first element that has a style with a counter
        var element = doc.RootElement.GetElementsByTagName("text")[0] as SVGElement;

        // 3. Obtain the computed style declaration for the element
        CSSStyleDeclaration style = element.GetComputedStyle();

        // 4. Retrieve the CSS value for the property that holds a counter.
        //    Here we use "counter-reset" as an example.
        CSSValue cssVal = style.GetPropertyCSSValue("counter-reset");

        // 5. Cast to CSSPrimitiveValue (the value is a primitive)
        CSSPrimitiveValue primVal = cssVal as CSSPrimitiveValue;

        // 6. Verify that the primitive type is a counter
        if (primVal != null && primVal.PrimitiveType == CSSPrimitiveValue.CSS_COUNTER)
        {
            // 7. Get the Counter object
            Counter counter = primVal.GetCounterValue();

            // 8. Use the Counter interface (identifier and integer value are typical members)
            Console.WriteLine($"Counter name : {counter.Identifier}");
            Console.WriteLine($"Counter value: {counter.Value}");
        }
        else
        {
            Console.WriteLine("The requested property does not contain a counter value.");
        }
    }
}
