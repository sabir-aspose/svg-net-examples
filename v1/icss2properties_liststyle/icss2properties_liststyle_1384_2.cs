using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. Grab the first <text> element – it will be used as a list item
        var textElem = (SvgTextElement)doc.RootElement.GetElementsByTagName("text")[0];

        // 3. The element’s style is exposed as ICSSStyleDeclaration,
        //    which inherits ICSS2Properties (so ListStyle is available)
        var style = (ICSSStyleDeclaration)textElem.Style;

        // 4. Set the CSS list‑style shorthand
        style.ListStyle = "disc inside url('bullet.png')";

        // 5. (Optional) Verify the generated CSS text
        Console.WriteLine("Resulting style block:");
        Console.WriteLine(style.CSSText);   // e.g. "list-style: disc inside url('bullet.png');"

        // 6. Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
