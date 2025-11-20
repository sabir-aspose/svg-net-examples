using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // DOM classes (Element, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (or any element you need)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as Element;

        // The live token list that represents the element's "class" attribute
        DOMTokenList classList = rect.ClassList;

        // Check whether the class "highlight" is already present
        bool hasHighlight = classList.Contains("highlight");
        Console.WriteLine($"Has 'highlight' class? {hasHighlight}");

        // If it is missing, add it
        if (!hasHighlight)
        {
            classList.Add("highlight");
            Console.WriteLine("Added 'highlight' class.");
        }

        // Show all classes currently on the element
        Console.WriteLine("Current classes:");
        for (uint i = 0; i < classList.Length; i++)
            Console.WriteLine($" - {classList[i]}");

        // (Optional) save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
