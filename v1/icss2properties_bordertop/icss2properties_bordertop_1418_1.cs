using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <rect> element (or any element you want to style)
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // 3. The element implements ICSS2Properties – cast to the interface
        var cssProps = (ICSS2Properties)rect;

        // 4. Set the CSS border‑top shorthand
        //    Syntax: "<border‑width> <border‑style> <border‑color>"
        cssProps.BorderTop = "3px solid #ff0000";

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
