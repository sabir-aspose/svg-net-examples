using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document with a <text> element.
        var doc = new SVGDocument();
        var text = (SVGTextElement)doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Hello World!";               // initial text
        doc.RootElement.AppendChild(text);

        // 2. The actual character data lives in the first child of <text>
        //    (a Text node that derives from CharacterData).
        var charData = text.FirstChild as CharacterData;
        Console.WriteLine($"Original data : {charData.Data}");

        // 3. Replace the word "World" with "Aspose".
        int offset = charData.Data.IndexOf("World");      // start position
        int count  = "World".Length;                     // characters to remove
        charData.ReplaceData(offset, count, "Aspose");   // <-- the API call

        // 4. Verify the change.
        Console.WriteLine($"After ReplaceData : {charData.Data}");
    }
}
