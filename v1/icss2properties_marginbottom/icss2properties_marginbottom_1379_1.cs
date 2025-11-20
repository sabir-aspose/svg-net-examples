using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a rectangle that we will style.
        SvgRectElement rect = doc.CreateElement<SvgRectElement>();
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "120");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "lightblue");

        // 3. Access the element's style (it implements ICSS2Properties).
        if (rect.Style is ICSS2Properties cssProps)
        {
            // Set the margin‑bottom using the MarginBottom property.
            cssProps.MarginBottom = "30px";   // any valid CSS length value
        }

        // 4. Append the rectangle to the document and save.
        doc.RootElement.AppendChild(rect);
        doc.Save("MarginBottomExample.svg");

        Console.WriteLine("SVG saved – rectangle has margin‑bottom = 30px.");
    }
}
