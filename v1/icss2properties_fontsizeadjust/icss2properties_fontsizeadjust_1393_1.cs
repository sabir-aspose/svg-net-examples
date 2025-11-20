using Aspose.Svg;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class FontSizeAdjustDemo
{
    static void Main()
    {
        // 1. Load an SVG document (any SVG that contains a <text> element)
        var svgDoc = new SvgDocument("input.svg");

        // 2. Locate a text element – the element implements ICSS2Properties
        //    (the exact way you obtain the element depends on your SVG structure)
        var textElement = (ICSS2Properties)svgDoc.RootElement
                                               .GetElementsByTagName("text")[0];

        // 3. Apply the font‑size‑adjust value (e.g., 0.5 = 50 % of the default aspect ratio)
        textElement.FontSizeAdjust = "0.5";

        // 4. Save the modified SVG
        svgDoc.Save("output.svg");
    }
}
