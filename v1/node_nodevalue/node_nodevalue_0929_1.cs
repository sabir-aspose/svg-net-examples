using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the SVG file contains a <text> element)
        var doc = new SvgDocument("sample.svg");

        // 2. Find the first <text> element – any node‑type can be used here.
        //    GetElementsByTagName is a common DOM method; the returned collection
        //    contains objects derived from Node.
        var textElements = doc.GetElementsByTagName("text");
        if (textElements.Length == 0)
        {
            Console.WriteLine("No <text> element found.");
            return;
        }

        // 3. The first <text> node
        Node textNode = textElements[0];

        // 4. Show the original value (for a text node this is the displayed string)
        Console.WriteLine("Original NodeValue: " + textNode.NodeValue);

        // 5. Change the text content using the NodeValue setter
        textNode.NodeValue = "Hello, Aspose.SVG!";

        // 6. Verify the change
        Console.WriteLine("Modified NodeValue: " + textNode.NodeValue);

        // 7. Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
