using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. Grab the first <text> element – it implements ICSS2Properties
        var textElement = doc.RootElement.GetElementsByTagName("text")[0] as SVGElement;

        // 3. Cast its CSS properties to ICSS2Properties
        var cssProps = textElement?.CssProperties as ICSS2Properties;
        if (cssProps == null)
        {
            Console.WriteLine("Element does not expose ICSS2Properties.");
            return;
        }

        // 4. Read the current widows value (may be empty if not set)
        Console.WriteLine($"Current widows: {cssProps.Widows}");

        // 5. Set the widows property – e.g., require at least 2 lines at the top of a page
        cssProps.Widows = "2";

        // 6. Save the modified SVG
        doc.Save("sample_modified.svg");
        Console.WriteLine("Widows property set to 2 and SVG saved.");
    }
}
