using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var doc = new SvgDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = (SvgRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. The element’s style implements ICSS2Properties – cast to it
        var css = (ICSS2Properties)rect.Style;

        // 4. Read the current top‑border width (optional)
        Console.WriteLine($"Current border‑top‑width: {css.BorderTopWidth}");

        // 5. Set a new top‑border width
        css.BorderTopWidth = "6px";

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
