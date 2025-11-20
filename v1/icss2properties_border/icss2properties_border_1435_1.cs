using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        SvgDocument doc = new SvgDocument();

        // 2. Add a simple <rect> element
        SvgElement rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "160");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "lightblue");

        // 3. Cast the element to ICSS2Properties and set the border shorthand
        ICSS2Properties css = (ICSS2Properties)rect;
        css.Border = "4px solid #ff0000";   // ← the API element we are demonstrating

        // 4. Attach the rectangle to the SVG root and save the file
        doc.RootElement.AppendChild(rect);
        doc.Save("border_example.svg");
    }
}
