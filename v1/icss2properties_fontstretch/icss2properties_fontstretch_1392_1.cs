using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class FontStretchDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SvgDocument();

        // 2. Add a <text> element.
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "50");
        text.TextContent = "Condensed text";

        // 3. The element’s style implements ICSS2Properties – set font‑stretch.
        //    (The cast is safe because all style objects implement the interface.)
        var style = (ICSS2Properties)text.Style;
        style.FontStretch = "condensed";   // other values: ultra-condensed, expanded, etc.

        // 4. Append the element to the SVG root and save.
        doc.RootElement.AppendChild(text);
        doc.Save("FontStretchExample.svg");

        Console.WriteLine("SVG saved – open FontStretchExample.svg to see the effect.");
    }
}
