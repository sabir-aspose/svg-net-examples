using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");   // replace with your file

        // 2. Find an element you want to change – e.g. the first <rect>
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;

        // 3. Cast the element to ICSS2Properties and set the cursor
        if (rect is ICSS2Properties cssProps)
        {
            cssProps.Cursor = "pointer";   // show hand cursor on hover
        }

        // 4. Save the modified SVG
        doc.Save("output.svg");
    }
}
