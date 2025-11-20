using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CounterDemo
{
    static void Main()
    {
        // 1. Load an SVG document that contains a counter in a style rule.
        //    Example SVG fragment:
        //    <text style="content:counter(section)" />
        var doc = new SVGDocument("counter-example.svg");

        // 2. Get the first <text> element (the one that uses the counter).
        var textElem = (SVGTextElement)doc.RootElement
                                          .GetElementsByTagName("text")[0];

        // 3. Access the CSS value of the "content" property.
        //    The DOM returns a CSSPrimitiveValue for the property.
        CSSPrimitiveValue contentValue = (CSSPrimitiveValue)textElem
                                            .Style.GetPropertyCSSValue("content");

        // 4. Convert the primitive value to a Counter object.
        Counter counter = contentValue.GetCounterValue();

        // 5. Read and display the counter parts.
        Console.WriteLine($"Identifier : {counter.Identifier}");
        Console.WriteLine($"ListStyle  : {counter.ListStyle}");
        Console.WriteLine($"Separator  : {counter.Separator}");
    }
}
