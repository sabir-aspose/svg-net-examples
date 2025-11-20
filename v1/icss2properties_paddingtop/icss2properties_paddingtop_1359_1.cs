using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SvgDocument();                 // empty SVG document
        var rect = doc.CreateElement("rect");        // <rect> element
        doc.RootElement.AppendChild(rect);           // add it to <svg>

        // 2. The <rect> element implements ICSS2Properties, so we can cast it.
        if (rect is ICSS2Properties cssProps)
        {
            // 3. Set the top‑padding using the PaddingTop property.
            cssProps.PaddingTop = "12px";

            // 4. Verify the value was stored.
            Console.WriteLine($"Padding‑top = {cssProps.PaddingTop}");
        }
        else
        {
            Console.WriteLine("The element does not support CSS2 properties.");
        }

        // (Optional) Save the SVG to see the effect in a viewer.
        // doc.Save("output.svg");
    }
}
