using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // for Document, Element, HTMLCollection

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var doc = new Document("sample.svg");

        // 2. Find every element that has the class "highlight"
        HTMLCollection highlighted = doc.GetElementsByClassName("highlight");

        // 3. Report how many elements were found
        Console.WriteLine($"Found {highlighted.Length} element(s) with class \"highlight\".");

        // 4. Iterate through the collection and print each element's tag name
        for (int i = 0; i < highlighted.Length; i++)
        {
            var elem = highlighted.Item(i) as Element;
            Console.WriteLine($"[{i}] <{elem.TagName}>");
        }
    }
}
