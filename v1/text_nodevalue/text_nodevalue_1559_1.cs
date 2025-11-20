using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // SVG‑specific element types

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file.
        var doc = new SvgDocument("sample.svg");

        // 2. Locate the first <text> element in the document.
        //    QuerySelector is part of the DOM API (see context).
        var textElement = (SvgTextElement)doc.QuerySelector("text");

        // 3. The actual characters are stored in a child Text node.
        //    FirstChild returns that node (the Text class inherits from Node).
        var textNode = (Text)textElement.FirstChild;

        // 4. Read the current value.
        string original = textNode.NodeValue;
        Console.WriteLine($"Original text node value: \"{original}\"");

        // 5. Change the value of the text node.
        textNode.NodeValue = "Aspose.SVG updated";

        // 6. Verify the change.
        Console.WriteLine($"Updated text node value: \"{textNode.NodeValue}\"");

        // (Optional) Save the modified SVG.
        // doc.Save("sample-updated.svg");
    }
}
