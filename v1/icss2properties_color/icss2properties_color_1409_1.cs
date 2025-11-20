using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // SVG DOM
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <rect> element (or any element you want to style)
        var rect = (SvgElement)doc.GetElementsByTagName("rect")[0];

        // 3. Cast the element to ICSS2Properties – the interface is implemented
        //    by all elements that can have CSS2 properties.
        var cssProps = (ICSS2Properties)rect;

        // 4. Read the current colour (may be empty if not set)
        Console.WriteLine("Original color: " + cssProps.Color);

        // 5. Change the colour using a CSS colour string
        cssProps.Color = "steelblue";   // any valid CSS colour

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
