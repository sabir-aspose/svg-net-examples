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

        // 2. Add a rectangle (width 300 px, height 100 px)
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "300");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");

        // 3. Cast the rectangle to ICSS2Properties and set max‑width
        if (rect is ICSS2Properties cssProps)
        {
            // Limit the rectangle to at most 150 px wide
            cssProps.MaxWidth = "150px";
        }

        // 4. Append the rectangle to the SVG root
        doc.DocumentElement.AppendChild(rect);

        // 5. Save the SVG – the rectangle will be rendered no wider than 150 px
        doc.Save("MaxWidthExample.svg");
        Console.WriteLine("SVG saved with MaxWidth applied.");
    }
}
