using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <text> element – any element that can have a style works
        var textElement = (SvgTextElement)doc.RootElement.GetElementsByTagName("text")[0];

        // 3. The element’s style implements ICSS2Properties; set the volume
        var cssProps = (ICSS2Properties)textElement.Style;
        cssProps.Volume = "0.7";               // 70 % of the default loudness

        // 4. Save the modified SVG
        doc.Save("output.svg");
    }
}
