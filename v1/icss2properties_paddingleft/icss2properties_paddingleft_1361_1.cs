using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <rect> element that will receive the padding‑left style.
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "lightblue");

        // 3. The <rect> implements ICSS2Properties, so we can set PaddingLeft.
        //    This adds an inline style: style="padding-left:30px"
        rect.PaddingLeft = "30px";

        // 4. Append the rectangle to the SVG root.
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG to a file.
        doc.Save("padding-left-example.svg");
        Console.WriteLine("SVG saved – check padding-left on the rectangle.");
    }
}
