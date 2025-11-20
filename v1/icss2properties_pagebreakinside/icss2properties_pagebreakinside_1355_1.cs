using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SvgDocument();

        // 2. Add a simple rectangle that will be printed.
        var rect = doc.CreateElement("rect") as SvgRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "lightblue");
        doc.RootElement.AppendChild(rect);

        // 3. Access the style declaration of the rectangle.
        //    The Style object implements ICSS2Properties, so we can set PageBreakInside.
        ICSS2Properties style = rect.Style;
        style.PageBreakInside = "avoid";   // keep the rectangle on a single page

        // 4. Save the SVG – when later rendered to a paged format the rule will be honoured.
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with PageBreakInside='avoid'.");
    }
}
