using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Add a simple <rect> that will receive the content
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "lightblue");
        root.AppendChild(rect);

        // 3. Access the element's style (implements ICSS2Properties)
        var style = (ICSS2Properties)rect.Style;

        // 4. Set the CSS2 'content' property – this will be shown as a pseudo‑element
        style.Content = "\"Hello SVG\"";   // note the quoted string as required by CSS

        // 5. Save the SVG to file
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with content property applied.");
    }
}
