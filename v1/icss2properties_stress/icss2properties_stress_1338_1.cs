using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Load or create an SVG document
        var doc = new SVGDocument();

        // 2. Create a <text> element that will contain spoken text
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Hello world";

        // 3. Access the CSS2 style interface of the element
        //    (the Style property implements ICSS2Properties)
        var css = (ICSS2Properties)text.Style;

        // 4. Set the stress property – any valid CSS value (e.g., "moderate")
        css.Stress = "moderate";

        // 5. Add the element to the SVG root and save the file
        doc.RootElement.AppendChild(text);
        doc.Save("output.svg");
    }
}
