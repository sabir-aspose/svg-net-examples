using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document.
        var doc = new SvgDocument("input.svg");

        // 2. Find a <text> element (or any element you want to style).
        //    Here we simply take the first <text> node in the document.
        var textNode = (SvgTextElement)doc.RootElement
                                          .GetElementsByTagName("text")[0];

        // 3. The Style object of an SVG element implements ICSS2Properties.
        var cssProps = (ICSS2Properties)textNode.Style;

        // 4. Set the CSS2 “orphans” property.
        //    This tells the renderer to keep at least 2 lines together.
        cssProps.Orphans = "2";

        // 5. Save the modified SVG.
        doc.Save("output.svg");
        Console.WriteLine("Orphans property set and SVG saved.");
    }
}
