using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new SVGDocument("input.svg");

        // Find the first <rect> element (any element works)
        var rect = (Element)doc.GetElementsByTagName("rect")[0];

        // Get the "fill" attribute object
        var fillAttr = (Attr)rect.Attributes.GetNamedItem("fill");

        // 1. Read the current attribute text content
        Console.WriteLine("Original fill: " + fillAttr.TextContent);

        // 2. Change the attribute value using TextContent
        fillAttr.TextContent = "#ff0000";   // set fill to red

        // Verify the change
        Console.WriteLine("Updated fill: " + fillAttr.TextContent);

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
