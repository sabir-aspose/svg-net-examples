using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var document = new SVGDocument("input.svg");

        // 2. Find the first element that can have a border (e.g. a <rect>)
        //    All SVG elements that support CSS implement ICSS2Properties via their Style property.
        var rect = document.RootElement.GetElementsByTagName("rect")[0] as SVGRectElement;
        if (rect == null) return;

        // 3. Access the CSS style interface
        var css = rect.Style as ICSS2Properties;
        if (css == null) return;

        // 4. Read the current left‑border colour (may be empty if not set)
        Console.WriteLine("Current border‑left‑color: " + css.BorderLeftColor);

        // 5. Set a new left‑border colour
        css.BorderLeftColor = "#ff0000";   // red

        // 6. (Optional) Save the modified SVG
        document.Save("output.svg");
    }
}
