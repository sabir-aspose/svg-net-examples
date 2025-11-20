using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any simple file that contains a <text> element)
        var doc = new SvgDocument("sample.svg");

        // 2. Locate the first <text> element.
        //    The first child of a <text> element is a CharacterData node that holds the actual text.
        var textElement = (SvgText)doc.RootElement.GetElementsByTagName("text")[0];
        var charData = (CharacterData)textElement.FirstChild;

        // 3. Read the current text using the Data property.
        Console.WriteLine("Original text: " + charData.Data);

        // 4. Replace the whole text by assigning to Data.
        charData.Data = "Hello Aspose.SVG";

        // 5. Append more characters.
        charData.AppendData(" – demo");

        // 6. Replace a part of the string (replace "Aspose" with "World").
        //    Offset and count are measured in 16‑bit units (the same as .NET string indices).
        int offset = charData.Data.IndexOf("Aspose");
        charData.ReplaceData(offset, "Aspose".Length, "World");

        // 7. Extract a substring (first 5 characters).
        string firstFive = charData.SubstringData(0, 5);

        // 8. Show the final results.
        Console.WriteLine("Modified text: " + charData.Data);
        Console.WriteLine("First 5 chars : " + firstFive);
        Console.WriteLine("Length property: " + charData.Length);
    }
}
