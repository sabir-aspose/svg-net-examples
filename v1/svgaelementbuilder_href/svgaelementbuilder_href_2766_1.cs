using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build an <a> element and set its href attribute.
        var aBuilder = new SVGAElementBuilder(doc)
                           .Href("https://example.com");   // <-- sets xlink:href

        // 3. (Optional) Add a simple text node inside the link.
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Visit Example.com";

        // 4. Append the text to the <a> element.
        aBuilder.Element.AppendChild(text);

        // 5. Append the completed <a> element to the SVG root.
        doc.RootElement.AppendChild(aBuilder.Element);

        // 6. Save the SVG file.
        doc.Save("linked.svg");
        Console.WriteLine("SVG with <a href> created.");
    }
}
