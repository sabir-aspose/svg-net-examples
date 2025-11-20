using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <text> element
        var text = doc.CreateElementNS(SVGNamespace.SVG, "text");
        text.SetAttribute("x", "20");
        text.SetAttribute("y", "40");
        text.TextContent = "Aspose.SVG demo";

        // 3. Access the CSS‑2 style interface of the element
        //    (all SVG elements implement ICSS2Properties)
        var cssProps = (ICSS2Properties)text;

        // 4. Set the text‑decoration property – e.g. underline
        cssProps.TextDecoration = "underline";

        // 5. Append the element to the document root and save
        doc.RootElement.AppendChild(text);
        doc.Save("TextDecorationDemo.svg");

        Console.WriteLine("SVG saved – the text is underlined.");
    }
}
