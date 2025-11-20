using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <text> element (replace with any selector you need)
        var textNode = doc.RootElement.GetElementsByTagName("text")[0] as SVGElement;
        if (textNode == null)
        {
            Console.WriteLine("No <text> element found.");
            return;
        }

        // 3. Access the CSS2 properties of the element
        var cssProps = textNode.Style as ICSS2Properties;
        if (cssProps == null)
        {
            Console.WriteLine("Element does not expose ICSS2Properties.");
            return;
        }

        // 4. Set a pause of 500 ms before the element is spoken
        cssProps.Pause = "500ms";

        // 5. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Pause property set and SVG saved.");
    }
}
