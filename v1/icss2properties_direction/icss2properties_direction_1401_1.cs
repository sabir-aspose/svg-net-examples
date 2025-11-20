using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Create a <text> element that will display a short string.
        SvgElement text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Hello, world!";

        // 3. Cast the element to ICSS2Properties and set the CSS 'direction'.
        //    The interface is implemented by every SVG element.
        ICSS2Properties css = (ICSS2Properties)text;
        css.Direction = "rtl";          // right‑to‑left layout

        // 4. Add the element to the document tree.
        doc.RootElement.AppendChild(text);

        // 5. Save the SVG – you can open it in a browser to see the effect.
        doc.Save("direction_example.svg");

        Console.WriteLine("SVG saved – the <text> element uses direction: " + css.Direction);
    }
}
