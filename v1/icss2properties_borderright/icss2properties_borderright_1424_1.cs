using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle (width 100, height 50).
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "lightgray");

        // 3. The element’s style implements ICSS2Properties.
        //    Set the CSS border‑right property.
        var css = (ICSS2Properties)rect.Style;
        css.BorderRight = "4px solid red";   // ← the property we are interested in

        // 4. Append the rectangle to the SVG root and save the file.
        doc.RootElement.AppendChild(rect);
        doc.Save("border-right-example.svg");
    }
}
