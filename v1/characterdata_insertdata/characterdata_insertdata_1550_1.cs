using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Dom;            // DOM interfaces (CharacterData, etc.)

class InsertDataDemo
{
    static void Main()
    {
        // 1. Create a simple SVG document.
        var doc = new SvgDocument();

        // 2. Add a <text> element – it implements CharacterData.
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        doc.RootElement.AppendChild(text);

        // 3. Initialise the text content.
        var charData = (CharacterData)text;   // cast to CharacterData
        charData.Data = "Hello World";

        Console.WriteLine($"Before:  \"{charData.Data}\" (Length={charData.Length})");

        // 4. Insert a string at offset 6 (after "Hello ").
        charData.InsertData(6, "Aspose.SVG ");

        Console.WriteLine($"After:   \"{charData.Data}\" (Length={charData.Length})");

        // 5. (Optional) Save the SVG to see the result.
        doc.Save("InsertDataDemo.svg");
    }
}
