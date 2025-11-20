using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");   // replace with your file

        // 2. Pick the element that should cause a page break after it.
        //    Here we simply take the first <rect> element.
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;
        if (rect == null) return;

        // 3. The element’s style declaration implements ICSS2Properties.
        //    Cast it and set the page‑break‑after value.
        var cssProps = rect.Style as ICSS2Properties;
        if (cssProps != null)
        {
            cssProps.PageBreakAfter = "always";   // force a break after this element
        }

        // 4. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Page‑break‑after applied and file saved.");
    }
}
