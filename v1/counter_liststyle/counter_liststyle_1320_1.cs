using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that uses a counter in its list‑style.
        //    Example SVG (example.svg):
        //    <svg xmlns="http://www.w3.org/2000/svg">
        //        <style>
        //            .numbered { list-style: counter(myCounter, decimal); }
        //        </style>
        //        <text class="numbered">Item</text>
        //    </svg>
        SvgDocument doc = new SvgDocument("example.svg");

        // 2. Find the element that carries the style (the <text> element here).
        SvgElement text = doc.GetElementsByTagName("text")[0];

        // 3. Get the raw CSS value of the "list-style" property.
        //    The Style property implements ICSS2Properties, which exposes
        //    the ListStyle string and also lets us fetch the underlying CSS value.
        ICSS2Properties style = (ICSS2Properties)text.Style;
        string rawListStyle = style.ListStyle;               // e.g. "counter(myCounter, decimal)"
        Console.WriteLine($"Raw list‑style value: {rawListStyle}");

        // 4. Convert the CSS value to a CSSPrimitiveValue and then to a Counter.
        //    GetPropertyValue returns a CSSValue; we cast it to CSSPrimitiveValue.
        CSSPrimitiveValue cssValue = (CSSPrimitiveValue)text.Style.GetPropertyValue("list-style");
        Counter counter = cssValue.GetCounterValue();

        // 5. Read the ListStyle identifier from the Counter object.
        string listStyleId = counter.ListStyle;               // e.g. "decimal"
        Console.WriteLine($"Counter ListStyle identifier: {listStyleId}");
    }
}
