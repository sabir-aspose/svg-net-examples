using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CounterDemo
{
    static void Main()
    {
        // Load an SVG that contains a CSS rule using the counter() function.
        // (The SVG file is not shown – it only needs a style like:
        //   .chapter::before { content: counter(chapter); }
        // )
        SvgDocument doc = new SvgDocument("counter-demo.svg");

        // Get the first element that has a style we want to inspect.
        // (In a real scenario you would locate the element you need.)
        SvgElement element = doc.RootElement;   // root for simplicity

        // -----------------------------------------------------------------
        // 1️⃣ Obtain the CSS value for the property that uses counter().
        //    The actual call to retrieve the value is performed through
        //    CSSStyleDeclaration.GetPropertyCSSValue – this call is
        //    outside the scope of the provided documentation, so it is
        //    shown as a comment.
        // -----------------------------------------------------------------
        // CSSStyleDeclaration style = element.Style;
        // CSSPrimitiveValue cssVal = style.GetPropertyCSSValue("content");

        // For the purpose of this minimal example we assume we already have
        // the CSSPrimitiveValue instance (named cssVal) that represents the
        // counter() function.
        CSSPrimitiveValue cssVal = GetCounterCssValueSomehow(element); // placeholder

        // -----------------------------------------------------------------
        // 2️⃣ Check that the primitive type is a counter.
        // -----------------------------------------------------------------
        if (cssVal.PrimitiveType == CSSPrimitiveValue.CSS_COUNTER)
        {
            // -----------------------------------------------------------------
            // 3️⃣ Retrieve the Counter object.
            // -----------------------------------------------------------------
            Counter counter = cssVal.GetCounterValue();

            // -----------------------------------------------------------------
            // 4️⃣ Use the Counter properties.
            // -----------------------------------------------------------------
            Console.WriteLine($"Counter identifier : {counter.Identifier}");
            Console.WriteLine($"List style          : {counter.ListStyle}");
            Console.WriteLine($"Separator           : {counter.Separator}");
        }
        else
        {
            Console.WriteLine("The CSS value is not a counter.");
        }
    }

    // -------------------------------------------------------------------------
    // Helper stub – in real code you would get the CSSPrimitiveValue from the
    // element’s style declaration. This stub exists only so the sample
    // compiles without relying on undocumented members.
    // -------------------------------------------------------------------------
    private static CSSPrimitiveValue GetCounterCssValueSomehow(SvgElement element)
    {
        throw new NotImplementedException(
            "Replace this stub with element.Style.GetPropertyCSSValue(\"content\")");
    }
}
