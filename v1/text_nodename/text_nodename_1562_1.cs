using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG that contains a <text> element.
        const string svg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='50'>
                                <text x='10' y='30'>Hello Aspose.SVG</text>
                             </svg>";

        // Parse the SVG string into an SVGDocument.
        var doc = new SVGDocument();
        doc.LoadSvg(svg);

        // 2. Locate the first <text> element.
        var textElement = (Text)doc.DocumentElement
                                   .GetElementsByTagName("text")[0];

        // 3. The <text> element itself is an element node.
        Console.WriteLine($"Element NodeName : {textElement.NodeName}");   // prints "text"

        // 4. Its first child is the actual text node that holds the characters.
        var textNode = (Text)textElement.FirstChild;

        // 5. Use Text.NodeName to see the node type name.
        Console.WriteLine($"Text NodeName    : {textNode.NodeName}");      // prints "#text"

        // 6. (Optional) Show the text content for comparison.
        Console.WriteLine($"Text content     : {textNode.TextContent}");
    }
}
