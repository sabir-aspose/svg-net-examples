using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                // SVG DOM types
using Aspose.Svg.Dom.Css;            // ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element that has a style works)
        var rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. The element’s style implements ICSS2Properties – cast to the interface
        var style = rect.Style as ICSS2Properties;
        if (style == null) throw new InvalidOperationException("Style does not implement ICSS2Properties.");

        // 4. Set the CSS height using the Height property
        style.Height = "200px";   // any valid CSS length (e.g., "50%", "10em", "auto")

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
