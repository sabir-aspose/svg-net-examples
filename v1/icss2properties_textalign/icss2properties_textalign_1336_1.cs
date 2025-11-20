using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <text> element that will hold some text
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "50");
        text.SetAttribute("y", "50");
        text.TextContent = "Hello, Aspose.SVG!";

        // 3. Access the element's style (ICSS2Properties) and set text‑align
        //    The Style property implements ICSS2Properties, so we can use it directly.
        ICSS2Properties style = (ICSS2Properties)text.Style;
        style.TextAlign = "center";   // possible values: left, right, center, justify, start, end

        // 4. Append the element to the SVG root
        doc.RootElement.AppendChild(text);

        // 5. Save the SVG to a file
        doc.Save("TextAlignExample.svg");
        Console.WriteLine("SVG saved – open TextAlignExample.svg to see the centered text.");
    }
}
