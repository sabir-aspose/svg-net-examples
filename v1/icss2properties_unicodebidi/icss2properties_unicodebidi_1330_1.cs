using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a simple <text> element
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "مرحبا world";
        root.AppendChild(text);

        // 3. Obtain the style declaration of the element.
        //    The Style property implements ICSS2Properties.
        var style = text.Style as ICSS2Properties;

        // 4. Set the unicode‑bidi property.
        style.UnicodeBidi = "embed";   // possible values: normal | embed | bidi-override

        // 5. Save the SVG (optional – just to see the result)
        doc.Save("unicode-bidi.svg");
        Console.WriteLine("SVG saved with unicode‑bidi = embed");
    }
}
