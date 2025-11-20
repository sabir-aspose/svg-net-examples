using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a <text> element.
        var doc = new SVGDocument("sample.svg");

        // Find the first <text> element.
        var textNode = (SVGTextElement)doc.GetElementsByTagName("text")[0];

        // The Text node implements CharacterData, so we can work with its data.
        Console.WriteLine("Original text: " + textNode.Data);   // e.g. "Hello"

        // Append more characters to the existing text.
        textNode.AppendData(" world!");

        // Verify the change.
        Console.WriteLine("After AppendData: " + textNode.Data);   // "Hello world!"
        Console.WriteLine("Length (16‑bit units): " + textNode.Length);

        // Optionally, save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
