using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first <rect> element (any element works)
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Retrieve the attribute node for the "fill" attribute
        Attr fillAttr = rect.GetAttributeNode("fill");

        // 4. Use Attr.Name to obtain the attribute's name
        Console.WriteLine($"Attribute name : {fillAttr.Name}");
        // 5. (Optional) Show the attribute's value
        Console.WriteLine($"Attribute value: {fillAttr.Value}");
    }
}
