using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (or create a new one)
        SvgDocument doc = new SvgDocument("input.svg");

        // Find the first <rect> element – any element that supports style works
        SvgElement rect = doc.RootElement.GetElementsByTagName("rect")[0];

        // The Style object implements ICSS2Properties
        ICSS2Properties style = rect.Style as ICSS2Properties;

        if (style != null)
        {
            // Set bottom padding to 15 pixels
            style.PaddingBottom = "15px";

            // (optional) you can also set the other padding sides
            style.PaddingTop    = "5px";
            style.PaddingLeft   = "8px";
            style.PaddingRight  = "8px";
        }

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
