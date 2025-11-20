using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple <rect> element.
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");   // initial width
        rect.SetAttribute("height", "40");
        rect.SetAttribute("fill", "lightblue");

        // 3. The <rect> element implements ICSS2Properties, so we can set MinWidth.
        //    This forces the rectangle to never become narrower than 150 px
        //    when later layout or transformations are applied.
        var cssProps = rect as ICSS2Properties;
        if (cssProps != null)
        {
            cssProps.MinWidth = "150px";
        }

        // 4. Append the rectangle to the SVG root and save the file.
        doc.RootElement.AppendChild(rect);
        doc.Save("MinWidthExample.svg");

        Console.WriteLine("SVG saved – the rectangle now has min‑width = 150px.");
    }
}
