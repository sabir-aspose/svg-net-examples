using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Find the first <text> element (or any element that can contain text)
        var textElement = doc.RootElement.GetElementsByTagName("text")[0] as Element;

        // 1. Read the current text content
        Console.WriteLine("Original: " + textElement.TextContent);

        // 2. Change the text content
        textElement.TextContent = "Hello, Aspose.SVG!";

        // 3. Verify the change
        Console.WriteLine("Modified: " + textElement.TextContent);

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
