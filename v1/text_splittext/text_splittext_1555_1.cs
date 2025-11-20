using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Dom;            // DOM classes

class SplitTextDemo
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root is created automatically)
        var doc = new Document();

        // 2. Add a <text> element with some content
        Text txt = doc.CreateTextNode("HelloAsposeSVG");
        doc.DocumentElement.AppendChild(txt);   // <text>HelloAsposeSVG</text>

        // 3. Split the text node after the 5th character ("Hello|AsposeSVG")
        Text secondPart = txt.SplitText(5);

        // 4. Show the contents of the two sibling nodes
        Console.WriteLine("First part : " + txt.TextContent);       // -> Hello
        Console.WriteLine("Second part: " + secondPart.TextContent); // -> AsposeSVG
    }
}
