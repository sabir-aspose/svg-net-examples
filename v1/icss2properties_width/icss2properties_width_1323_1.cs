using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a <rect>.
        var doc = new SVGDocument("input.svg");   // input.svg must exist

        // 2. Find the first <rect> element.
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // 3. Obtain the CSS style object of the element.
        //    The Style property implements ICSS2Properties.
        var css = (ICSS2Properties)rect.Style;

        // 4. Read the current width (optional).
        Console.WriteLine($"Original width: {css.Width}");

        // 5. Set a new width – any valid CSS length string.
        css.Width = "200px";

        // 6. Save the modified SVG.
        doc.Save("output.svg");
    }
}
