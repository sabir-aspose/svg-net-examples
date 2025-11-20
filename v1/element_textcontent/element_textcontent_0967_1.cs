using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Dom;           // DOM classes (Element, Document, etc.)

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file.
        var doc = new SvgDocument("input.svg");

        // 2. Find the first <text> element (any CSS selector works).
        Element textElement = doc.QuerySelector("text");
        if (textElement == null)
        {
            Console.WriteLine("No <text> element found.");
            return;
        }

        // 3. Read the current textual content.
        string original = textElement.TextContent;
        Console.WriteLine($"Original text: {original}");

        // 4. Replace the whole text of the element.
        textElement.TextContent = "Hello, Aspose.SVG!";

        // 5. Save the modified SVG.
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with new text.");
    }
}
