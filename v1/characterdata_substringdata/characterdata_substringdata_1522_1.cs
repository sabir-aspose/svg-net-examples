using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM classes (Document, Element, CharacterData)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace with your own path)
        var doc = new Document("sample.svg");

        // 2. Find the first <text> element in the document
        var textElement = (SvgTextElement)doc.GetElementsByTagName("text")[0];

        // 3. The <text> element’s first child is a CharacterData node that holds the actual text
        var charData = (CharacterData)textElement.FirstChild;

        // 4. Show the whole text (optional)
        Console.WriteLine("Full text: " + charData.Data);

        // 5. Extract a substring – e.g., characters 2‑6 (offset = 1, count = 5)
        string part = charData.SubstringData(offset: 1, count: 5);

        // 6. Output the result
        Console.WriteLine("Substring (offset 1, count 5): " + part);
    }
}
