using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <text> element
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "20");
        text.SetAttribute("y", "50");
        text.TextContent = "Hello Aspose.SVG";

        // 3. Apply a text‑shadow via the ICSS2Properties interface
        //    (the Style object implements ICSS2Properties)
        var style = (ICSS2Properties)text.Style;
        style.TextShadow = "2px 2px 4px #888888";

        // 4. Append the element to the root <svg>
        doc.RootElement.AppendChild(text);

        // 5. Save the SVG to a file
        doc.Save("TextShadowExample.svg");
        Console.WriteLine("SVG with text‑shadow saved.");
    }
}
