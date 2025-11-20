using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a <text> element that will be displayed as a list.
        SvgElement text = doc.CreateElement("text");
        text.SetAttribute("x", "20");
        text.SetAttribute("y", "30");
        text.TextContent = "Item 1\nItem 2\nItem 3";
        doc.RootElement.AppendChild(text);

        // 3. Obtain the style declaration for the element.
        //    Every SVG element implements ICSSStyleDeclaration via the Style property.
        ICSSStyleDeclaration style = text.Style;

        // 4. Set the CSS list‑style‑type property.
        //    This is the only line that uses ICSS2Properties.ListStyleType.
        style.ListStyleType = "disc";   // possible values: disc, circle, square, decimal, etc.

        // 5. (Optional) Write the SVG to a file to see the result.
        doc.Save("list-style-type.svg");
        Console.WriteLine("SVG saved – list‑style‑type set to 'disc'.");
    }
}
