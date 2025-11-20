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

        // 2. Find the first <rect> element (or any element that supports inline style)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as Element;

        // 3. Cast the element to IElementCSSInlineStyle to get the Style object
        var inlineStyle = rect as IElementCSSInlineStyle;
        if (inlineStyle == null) return;

        // 4. Read the current inline style (optional)
        Console.WriteLine("Original style: " + inlineStyle.Style.CSSText);

        // 5. Set a new inline style – e.g., change fill colour and add a stroke
        inlineStyle.Style.CSSText = "fill: #00AAFF; stroke: #000000; stroke-width: 2";

        // 6. Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
