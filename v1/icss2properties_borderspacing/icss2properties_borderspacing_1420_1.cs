using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // Load an existing SVG file (or create a new one)
        SvgDocument doc = new SvgDocument("input.svg");

        // Find the first element that can have a style – for demo we use a <rect>
        SvgElement rect = doc.RootElement.GetElementsByTagName("rect")[0] as SvgElement;

        // The Style property implements ICSS2Properties, so we can set BorderSpacing
        ICSS2Properties style = rect.Style;
        style.BorderSpacing = "12px 6px";   // 12 px horizontal, 6 px vertical

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Border‑spacing applied and file saved.");
    }
}
