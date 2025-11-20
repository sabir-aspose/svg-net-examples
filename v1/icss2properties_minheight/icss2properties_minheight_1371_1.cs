using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // SVG DOM
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGRectElement;

        // 3. Access its CSS property bag and cast to ICSS2Properties
        var cssProps = rect?.Style as ICSS2Properties;
        if (cssProps == null) return;

        // 4. Set the min‑height CSS property
        cssProps.MinHeight = "30px";          // any valid CSS length

        // 5. (Optional) read it back
        Console.WriteLine($"min-height = {cssProps.MinHeight}");

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
