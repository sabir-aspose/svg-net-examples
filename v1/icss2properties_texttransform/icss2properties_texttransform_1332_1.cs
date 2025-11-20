using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load or create a simple SVG document.
        var doc = new SvgDocument();
        var root = doc.RootElement;                     // <svg> element

        // 2. Add a <text> element.
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "40");
        text.TextContent = "Hello Aspose.SVG";

        // 3. Access the CSS style of the element – it implements ICSS2Properties.
        var style = (ICSS2Properties)text.Style;

        // 4. Apply a CSS text‑transform value.
        style.TextTransform = "uppercase";   // renders as "HELLO ASPOSE.SVG"

        // 5. Append the element to the SVG tree and save the result.
        root.AppendChild(text);
        doc.Save("TextTransformExample.svg");
        Console.WriteLine("SVG saved – open TextTransformExample.svg to see the effect.");
    }
}
