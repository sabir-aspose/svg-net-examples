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

        // 2. Pick the element whose list‑style you want to change.
        //    Here we use the first <g> element as an example.
        var element = doc.RootElement.GetElementsByTagName("g")[0] as SVGElement;

        // 3. The Style object implements ICSS2Properties, so we can set the property.
        //    The property is a plain string – use "inside" or "outside".
        element.Style.ListStylePosition = "inside";

        // 4. Save the modified SVG
        doc.Save("output.svg");
    }
}
