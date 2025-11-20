using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = (SVGRectElement)doc.RootElement
                                      .GetElementsByTagName("rect")[0];

        // 3. The element’s style implements ICSS2Properties
        var style = (ICSS2Properties)rect.Style;

        // 4. Set the CSS max‑height value
        style.MaxHeight = "120px";   // limit the rectangle to 120 px height

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
