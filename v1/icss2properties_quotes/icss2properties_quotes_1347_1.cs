using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SvgDocument("sample.svg");

        // 2. Get the first graphical element – for the demo we assume it exists
        SvgElement element = doc.RootElement.FirstChild as SvgElement;

        // 3. The element’s style declaration implements ICSS2Properties
        var cssProps = element?.Style as ICSS2Properties;
        if (cssProps == null) return;

        // 4. Read the current 'quotes' value (if any)
        Console.WriteLine("Current quotes: " + cssProps.Quotes);

        // 5. Set a new quotes definition
        cssProps.Quotes = "\"«\" \"»\" \"‹\" \"›\"";

        // 6. Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
