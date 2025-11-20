using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SvgElement;
        if (rect == null) throw new InvalidOperationException("No <rect> found.");

        // 3. Access the element's style (ICSS2Properties) and set z-index
        ICSS2Properties style = rect.Style;
        style.ZIndex = "10";               // bring this rectangle to the front
        // style.ZIndex = "0";             // default stacking order

        // 4. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Z‑index applied and file saved.");
    }
}
