using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a <text> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <text> node (any SVGElement works).
        var textNode = doc.GetElementsByTagName("text")[0] as SVGElement;
        if (textNode == null) return;

        // 3. The element’s style implements ICSS2Properties.
        //    Cast the style to the interface so we can access VerticalAlign.
        var cssProps = textNode.Style as ICSS2Properties;
        if (cssProps == null) return;

        // 4. Set the vertical‑align value.
        cssProps.VerticalAlign = "middle";   // other valid values: baseline, sub, 10px, etc.

        // 5. Save the modified SVG.
        doc.Save("sample_modified.svg");
        Console.WriteLine("Vertical‑align set to 'middle' and file saved.");
    }
}
