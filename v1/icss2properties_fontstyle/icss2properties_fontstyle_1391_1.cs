using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSSStyleDeclaration & ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SvgDocument();

        // 2. Add a simple <text> element
        var text = new SvgTextElement(doc);
        text.TextContent = "Hello, Aspose.SVG!";
        doc.RootElement.AppendChild(text);

        // 3. Obtain the style declaration of the element.
        //    SvgElement implements ICSSStyleDeclaration via its Style property.
        ICSSStyleDeclaration style = text.Style;

        // 4. Set the CSS font‑style using the ICSS2Properties.FontStyle property.
        style.FontStyle = "italic";          // possible values: normal | italic | oblique

        // (optional) set other font‑related properties for completeness
        style.FontFamily = "Arial";
        style.FontSize   = "24px";

        // 5. Save the SVG
        doc.Save("styled_text.svg");
        Console.WriteLine("SVG saved – the text is rendered in italic.");
    }
}
