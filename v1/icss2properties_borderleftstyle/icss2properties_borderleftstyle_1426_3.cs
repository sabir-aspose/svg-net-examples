using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var document = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = (SVGRectElement)document.GetElementsByTagName("rect")[0];

        // 3. The style of the element implements ICSS2Properties
        var cssProps = (ICSS2Properties)rect.Style;

        // 4. Set the left‑border style – this is the property you asked about
        //    (the property name follows the same pattern as BorderTopStyle)
        cssProps.BorderLeftStyle = "solid";

        // 5. Optionally set colour and width so the border is visible
        cssProps.BorderLeft = "2px solid #ff0000";   // combines width, style, colour
        // or set them separately:
        // cssProps.BorderLeftWidth = "2px";
        // cssProps.BorderLeftColor = "#ff0000";

        // 6. Save the modified SVG
        document.Save("output.svg");
    }
}
