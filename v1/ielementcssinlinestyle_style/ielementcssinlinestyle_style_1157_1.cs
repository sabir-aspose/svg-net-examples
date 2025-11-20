using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element that implements IElementCSSInlineStyle)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as IElementCSSInlineStyle;
        if (rect == null)
        {
            Console.WriteLine("No <rect> element found.");
            return;
        }

        // 3. Get the inline style declaration
        ICSSStyleDeclaration styleDecl = rect.Style;

        // 4. Replace the whole style text (adds a red fill and a black stroke)
        styleDecl.CSSText = "fill: red; stroke: black; stroke-width: 2";

        // 5. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Style updated and saved to output.svg");
    }
}
