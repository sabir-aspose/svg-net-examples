using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle (any element that implements ICSS2Properties).
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "lightblue");

        // 3. Cast the element to ICSS2Properties to access CSS‑2 properties.
        var cssProps = rect as ICSS2Properties;
        if (cssProps != null)
        {
            // Set the right‑border width – this uses the BorderRightWidth property.
            cssProps.BorderRightWidth = "4px";

            // (Optional) you can also set the style of the right border itself.
            // cssProps.BorderRight = "solid red";
        }

        // 4. Append the rectangle to the SVG root and save the file.
        doc.RootElement.AppendChild(rect);
        doc.Save("BorderRightWidthExample.svg");
        Console.WriteLine("SVG saved – check BorderRightWidth on the rectangle.");
    }
}
