using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = doc.GetElementsByTagName("rect")[0] as SVGElement;
        if (rect == null) return;

        // 3. The element’s style is an ICSSStyleDeclaration,
        //    which implements ICSS2Properties.
        ICSSStyleDeclaration style = rect.Style;

        // 4. Set a few CSS‑2 properties via the ICSS2Properties interface
        style.Display = "none";          // hide the rectangle
        style.Right   = "20px";          // position from the right edge
        style.Widows  = "2";             // CSS2 widows property (string)
        style.Speak   = "none";          // speech synthesis hint
        style.Richness = "0.8";          // voice richness hint

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
