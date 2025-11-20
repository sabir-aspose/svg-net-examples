using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;      // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a simple rectangle.
        SvgRect rect = (SvgRect)doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "120");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "lightgray");

        // 3. Access the element's CSS style (it implements ICSS2Properties)
        ICSS2Properties style = (ICSS2Properties)rect.Style;

        // 4. Set the border‑style using the BorderStyle property.
        style.BorderStyle = "solid";          // other values: "dashed", "dotted", "none", …
        style.BorderColor = "black";          // optional – also part of ICSS2Properties
        style.BorderWidth = "3px";

        // 5. Attach the rectangle to the document and save.
        doc.RootElement.AppendChild(rect);
        doc.Save("bordered_rect.svg");
    }
}
