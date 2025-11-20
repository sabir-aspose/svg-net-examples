using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Find all <rect> elements
        HTMLCollection rects = doc.GetElementsByTagName("rect");

        // Iterate and print each element's tag name
        foreach (Element elem in rects)
        {
            // The TagName property (if available) returns "rect"
            Console.WriteLine($"Element tag: {elem.TagName}");
        }
    }
}
