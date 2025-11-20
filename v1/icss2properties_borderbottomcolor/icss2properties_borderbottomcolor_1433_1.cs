using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a simple rectangle that will receive a bottom border.
        SvgRectElement rect = (SvgRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("stroke", "black");   // overall stroke
        rect.SetAttribute("stroke-width", "2");

        // 3. The Style object of an element implements ICSS2Properties.
        //    Cast it and set the bottom‑border colour.
        ICSS2Properties style = (ICSS2Properties)rect.Style;
        style.BorderBottomColor = "red";   // ← the API element we are demonstrating

        // 4. Add the rectangle to the document and save.
        doc.RootElement.AppendChild(rect);
        doc.Save("border-bottom-color.svg");
    }
}
