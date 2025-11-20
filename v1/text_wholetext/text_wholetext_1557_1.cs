using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class WholeTextDemo
{
    static void Main()
    {
        // Load an SVG file that contains a <text> element with several <tspan> children.
        var doc = new SvgDocument("sample.svg");          // SvgDocument is the entry point.
        var root = doc.RootElement;                      // The <svg> element.

        // Find the first <text> element (for demo purposes we just take the first one).
        var textNode = (Text)root.GetElementsByTagName("text")[0];

        // 1️⃣ Get the whole concatenated text.
        string whole = textNode.WholeText;
        Console.WriteLine("WholeText: " + whole);

        // 2️⃣ Replace the whole text with a new string.
        //    This removes all adjacent text nodes and leaves a single node.
        textNode.ReplaceWholeText("New unified text");

        // Verify the change.
        Console.WriteLine("After ReplaceWholeText: " + textNode.TextContent);
    }
}
