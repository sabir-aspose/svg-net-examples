using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file.
        var doc = new SvgDocument("input.svg");

        // 2. Pick any element you want to modify – here the first <rect>.
        var rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. The element’s Style object implements ICSS2Properties.
        var style = (ICSS2Properties)rect.Style;

        // 4. Set the left margin to 30 pixels.
        style.MarginLeft = "30px";

        // 5. Save the modified SVG.
        doc.Save("output.svg");
    }
}
