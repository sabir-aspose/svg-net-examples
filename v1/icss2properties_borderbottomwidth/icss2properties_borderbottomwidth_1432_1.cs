using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // Find the first <rect> element – any SVG element that supports CSS
        // implements ICSS2Properties, so we can cast its Style to that interface.
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;

        // The Style property implements ICSS2Properties
        var css = rect.Style as ICSS2Properties;

        // Set the bottom‑border width to 4 pixels
        css.BorderBottomWidth = "4px";

        // (Optional) also set style for visibility
        css.BorderBottomStyle = "solid";
        css.BorderBottomColor = "#ff0000";

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
