using System;
using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.Dom.Css;         // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document
        var doc = new SvgDocument("input.svg");

        // 2. Pick the first <rect> element (any element works)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. The element’s style implements ICSS2Properties
        ICSS2Properties style = rect.Style;

        // 4. Set the bottom‑border style to a solid line
        style.BorderBottomStyle = "solid";

        // 5. (optional) also set width and color so the border is visible
        style.BorderBottomWidth = "2px";
        style.BorderBottomColor = "red";

        // 6. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Border‑bottom‑style applied and file saved.");
    }
}
