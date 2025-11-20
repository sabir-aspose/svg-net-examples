using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <rect> element that we will style
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "160");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "lightblue");

        // 3. The <rect> element implements ICSS2Properties, so we can set padding
        if (rect is ICSS2Properties cssProps)
        {
            // Apply 15 px padding on all sides
            cssProps.Padding = "15px";
        }

        // 4. Append the rectangle to the SVG root
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG to a file (or stream)
        doc.Save("padded_rect.svg");
        Console.WriteLine("SVG saved – check padded_rect.svg");
    }
}
