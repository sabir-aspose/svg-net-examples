using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <text> element that will show the effect of line‑height.
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "First line\nSecond line\nThird line";

        // 3. The Style property implements ICSS2Properties – set line‑height.
        //    Any valid CSS value can be used; here we use a multiplier.
        var style = (ICSS2Properties)text.Style;
        style.LineHeight = "1.8";          // 180 % of the font size
        style.FontSize = "16px";          // make the text readable

        // 4. Append the element to the document and save.
        doc.RootElement.AppendChild(text);
        doc.Save("LineHeightExample.svg");

        Console.WriteLine("SVG saved – open LineHeightExample.svg to see the result.");
    }
}
