using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <text> element.
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <text> node in the document.
        //    GetElementsByTagName returns a NodeList; we cast the first item to Text.
        var textNode = (Text)doc.GetElementsByTagName("text")[0];

        // 3. Replace the whole logical text run with a new string.
        //    All adjacent text nodes are removed and a single node with the
        //    supplied content remains.
        textNode.ReplaceWholeText("Hello, Aspose.SVG!");

        // 4. (Optional) Verify the new content via the TextContent property.
        Console.WriteLine(textNode.TextContent);   // prints: Hello, Aspose.SVG!

        // 5. Save the modified SVG.
        doc.Save("output.svg");
    }
}
