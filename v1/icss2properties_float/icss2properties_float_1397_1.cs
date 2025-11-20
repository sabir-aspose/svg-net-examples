using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // SVG DOM
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var doc = new SvgDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SvgElement;
        if (rect == null) throw new InvalidOperationException("No <rect> found.");

        // 3. Access the CSS style object and cast it to ICSS2Properties
        var cssProps = rect.Style as ICSS2Properties;
        if (cssProps == null) throw new InvalidOperationException("Style does not implement ICSS2Properties.");

        // 4. Set the CSS float property – e.g. make the rectangle float to the right
        cssProps.Float = "right";

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
