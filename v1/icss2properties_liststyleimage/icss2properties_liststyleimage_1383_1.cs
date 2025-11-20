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

        // 2. Add a <ul> element that will hold the list items.
        SvgElement ul = doc.CreateElement("ul");
        doc.RootElement.AppendChild(ul);

        // 3. Obtain the style declaration for the <ul>.
        //    ICSSStyleDeclaration implements ICSS2Properties, so we can set ListStyleImage.
        ICSSStyleDeclaration style = ul.Style;   // 'Style' returns an ICSSStyleDeclaration

        // 4. Set the list‑style‑image property.
        //    The value must be a CSS‑compatible string, e.g. url('…') or none.
        style.ListStyleImage = "url('https://example.com/bullet.png')";

        // 5. (Optional) Add a couple of list items so the effect is visible.
        SvgElement li1 = doc.CreateElement("li");
        li1.TextContent = "First item";
        ul.AppendChild(li1);

        SvgElement li2 = doc.CreateElement("li");
        li2.TextContent = "Second item";
        ul.AppendChild(li2);

        // 6. Save the SVG.
        doc.Save("ListWithImage.svg");
        Console.WriteLine("SVG saved – open ListWithImage.svg to see the custom bullet image.");
    }
}
