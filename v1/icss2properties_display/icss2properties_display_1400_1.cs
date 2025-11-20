using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        SvgDocument doc = new SvgDocument("input.svg");

        // Find an element – here we use the element with id="myRect"
        SvgElement rect = doc.GetElementById("myRect");

        // The Style property implements ICSS2Properties
        ICSS2Properties css = rect.Style as ICSS2Properties;
        if (css != null)
        {
            // Hide the rectangle by setting display to "none"
            css.Display = "none";

            // Or make it visible again:
            // css.Display = "inline";
        }

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
