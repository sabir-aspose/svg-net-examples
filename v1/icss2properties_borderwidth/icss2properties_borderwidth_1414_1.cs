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

        // 2. Add a simple rectangle that we will style.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "lightblue");
        doc.RootElement.AppendChild(rect);

        // 3. Access the CSS style object of the rectangle.
        //    The Style property implements ICSS2Properties.
        var style = rect.Style as ICSS2Properties;

        // 4. Set the border‑width for all sides.
        //    Any valid CSS border‑width value can be used.
        style.BorderWidth = "4px";

        // 5. (Optional) Set the border style and colour so the border becomes visible.
        style.BorderStyle = "solid";          // also defined in ICSS2Properties
        style.BorderColor = "#ff0000";

        // 6. Save the SVG to a file.
        doc.Save("RectangleWithBorder.svg");
        Console.WriteLine("SVG saved – check RectangleWithBorder.svg");
    }
}
