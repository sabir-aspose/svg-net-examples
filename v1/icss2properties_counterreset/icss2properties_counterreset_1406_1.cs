using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        SvgDocument svg = new SvgDocument();

        // 2. Add a simple <text> element that will use a CSS counter.
        SvgElement text = svg.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Item 1";
        svg.RootElement.AppendChild(text);

        // 3. Obtain the style object of the element and set CounterReset.
        //    The Style property implements ICSS2Properties, so we can cast it.
        ICSS2Properties style = (ICSS2Properties)text.Style;
        style.CounterReset = "myCounter 0";   // reset (or create) a counter named myCounter

        // 4. Save the SVG – the <text> element now carries:
        //    style="counter-reset: myCounter 0"
        svg.Save("counter-reset-example.svg");
        Console.WriteLine("SVG saved.");
    }
}
