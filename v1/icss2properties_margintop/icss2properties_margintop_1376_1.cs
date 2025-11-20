using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("input.svg");

        // Get the first <rect> element – it implements ICSS2Properties via its Style property
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Cast the element's style to ICSS2Properties so we can access MarginTop
        var cssProps = (ICSS2Properties)rect.Style;

        // Set the top margin to 20 px
        cssProps.MarginTop = "20px";

        // (Optional) Verify the value was applied
        Console.WriteLine($"Margin‑top set to: {cssProps.MarginTop}");

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
