using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // SVG DOM types
using Aspose.Svg.Collections;   // DOMTokenList

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with a real file path)
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (or any element you need)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as Element;

        // The live token list that represents the "class" attribute
        DOMTokenList classList = rect.ClassList;

        Console.WriteLine($"Before toggle:  \"{classList.Value}\"");

        // Toggle a CSS class named "highlight"
        bool presentAfter = classList.Toggle("highlight");

        Console.WriteLine($"After toggle:   \"{classList.Value}\"");
        Console.WriteLine($"Token \"highlight\" present? {presentAfter}");

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
