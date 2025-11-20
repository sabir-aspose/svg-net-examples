using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (or create a new one)
        var doc = new SVGDocument("input.svg");

        // -------------------------------------------------
        // 1️⃣  Obtain an element whose style you want to change.
        //    Here we pick the first <rect> element.
        // -------------------------------------------------
        var rect = (SVGRectElement)doc.RootElement
                                      .GetElementsByTagName("rect")[0];

        // -------------------------------------------------
        // 2️⃣  The element’s Style implements ICSS2Properties.
        // -------------------------------------------------
        var cssProps = (ICSS2Properties)rect.Style;

        // -------------------------------------------------
        // 3️⃣  Set the top‑border style.
        // -------------------------------------------------
        cssProps.BorderTopStyle = "solid";   // any CSS value: solid, dashed, dotted, etc.

        // -------------------------------------------------
        // 4️⃣  Save the modified SVG.
        // -------------------------------------------------
        doc.Save("output.svg");
    }
}
