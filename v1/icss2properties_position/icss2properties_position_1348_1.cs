using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        SvgDocument doc = new SvgDocument();

        // 2. Add a rectangle that we will position manually
        SvgRect rect = new SvgRect(doc);
        rect.SetAttribute("width",  "120");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill",   "orange");

        // 3. Access the element's style (it implements ICSS2Properties)
        ICSS2Properties style = (ICSS2Properties)rect.Style;

        // 4. Set CSS positioning
        style.Position = "absolute";   // element is taken out of normal flow
        style.Top      = "30px";       // distance from the top of the SVG canvas
        style.Right    = "20px";       // distance from the right edge

        // 5. Append the rectangle to the root <svg> element
        doc.RootElement.AppendChild(rect);

        // 6. Save the result
        doc.Save("positioned_rect.svg");
    }
}
