using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Dom;            // DOM classes (Node, CharacterData, etc.)
using Aspose.Svg.Dom.Svg;        // SVG‑specific element classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the file can contain a <text> element)
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <text> element – it derives from CharacterData
        var textElem = doc.GetElementsByTagName("text")[0] as SvgTextElement;
        if (textElem == null) return;

        // 3. Read the whole character data
        string original = textElem.Data;               // property from CharacterData
        Console.WriteLine($"Original text: {original}");

        // 4. Show length (number of UTF‑16 code units)
        Console.WriteLine($"Length: {textElem.Length}");

        // 5. Replace the whole text
        textElem.Data = "Hello Aspose.SVG!";

        // 6. Extract a substring (first 5 characters)
        string sub = textElem.SubstringData(0, 5);
        Console.WriteLine($"Substring (0‑5): {sub}");

        // 7. ToString() returns the same as Data
        Console.WriteLine($"ToString(): {textElem.ToString()}");

        // 8. (optional) Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
