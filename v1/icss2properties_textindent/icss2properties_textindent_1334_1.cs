using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Create a <text> element.
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "20");   // horizontal start
        text.SetAttribute("y", "40");   // baseline
        text.TextContent = "First‑line indented";

        // 3. Set the CSS text‑indent via the TextIndent property.
        //    The Style property implements ICSSStyleDeclaration → ICSS2Properties.
        text.Style.TextIndent = "2em";   // indent the first line by 2 em

        // 4. Add the element to the SVG root and save.
        doc.Root.AppendChild(text);
        doc.Save("IndentedText.svg");
    }
}
