using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a rectangle element that we will position.
        SvgElement rect = doc.CreateElement("rect");
        rect.SetAttribute("width",  "120");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill",   "steelblue");

        // 3. Cast the element to ICSS2Properties and set the CSS 'top' value.
        //    (All SVG elements that support CSS inherit this interface.)
        ICSS2Properties css = (ICSS2Properties)rect;
        css.Top = "30px";          // equivalent to CSS: top:30px;

        // 4. Insert the rectangle into the SVG root.
        doc.RootElement.AppendChild(rect);

        // 5. Save the result.
        doc.Save("TopExample.svg");

        Console.WriteLine("SVG saved – rectangle has top = 30px.");
    }
}
