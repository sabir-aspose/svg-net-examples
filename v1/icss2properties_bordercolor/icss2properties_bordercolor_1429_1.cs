using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                // SVG DOM
using Aspose.Svg.Dom.Css;            // ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (or create a new document)
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <rect> element (any element that can have a border)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGRectElement;
        if (rect == null) return;

        // 3. The element’s style implements ICSS2Properties
        var css = rect.Style as ICSS2Properties;
        if (css == null) return;

        // 4. Read the current border‑color (may be empty if not set)
        Console.WriteLine("Original border‑color: " + css.BorderColor);

        // 5. Set a new border colour – any CSS colour string is accepted
        css.BorderColor = "red";          // equivalent to border-color: red;

        // 6. (Optional) also set the border width so the colour becomes visible
        css.Border = "2px solid red";

        // 7. Save the modified SVG
        doc.Save("output.svg");
    }
}
