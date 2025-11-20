using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        SvgDocument doc = new SvgDocument();

        // 2. Add a simple rectangle that we will style
        SvgRectElement rect = new SvgRectElement(doc);
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "150");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "lightgray");

        // 3. Access the element's style (it implements ICSS2Properties)
        //    and set the right‑border colour.
        rect.Style.BorderRightColor = "blue";   // ← CSS border-right-color

        // 4. Append the rectangle to the SVG root and save the file
        doc.RootElement.AppendChild(rect);
        doc.Save("BorderRightColorExample.svg");

        Console.WriteLine("SVG saved – right border will be blue.");
    }
}
