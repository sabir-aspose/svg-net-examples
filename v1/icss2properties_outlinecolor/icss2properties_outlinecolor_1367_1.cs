using System;
using Aspose.Svg;                     // core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // SVG DOM classes
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file path)
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;
        if (rect == null) return;

        // 3. The element’s style implements ICSS2Properties
        var cssProps = rect.Style as ICSS2Properties;
        if (cssProps == null) return;

        // 4. Set the outline‑color (any CSS colour string)
        cssProps.OutlineColor = "red";          // e.g. red, #00FF00, rgb(0,0,255)

        // 5. (Optional) also set outline width/style so the outline becomes visible
        cssProps.Outline = "2px solid";         // shorthand for width, style, colour
        // or individually:
        // cssProps.OutlineStyle = "solid";
        // cssProps.OutlineWidth = "2px";

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
