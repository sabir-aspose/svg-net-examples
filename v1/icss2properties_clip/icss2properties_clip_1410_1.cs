using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class ClipDemo
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        SvgDocument doc = new SvgDocument("input.svg");

        // 2. Get the first <rect> element (any element that implements ICSS2Properties works)
        SvgElement rect = doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. The element’s style implements ICSS2Properties – set the clip rectangle
        if (rect.Style is ICSS2Properties css)
        {
            // Clip to a rectangle: top=10px, right=120px, bottom=80px, left=20px
            css.Clip = "rect(10px, 120px, 80px, 20px)";
        }

        // 4. Save the modified SVG
        doc.Save("output.svg");
    }
}
