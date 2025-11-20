using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document
        var doc = new SVGDocument("sample.svg");   // sample.svg contains <rect id="box" fill="green"/>

        // 2. Find the <rect> element by its id
        var rect = doc.GetElementById("box") as Element;
        if (rect == null) return;

        // 3. Get the attribute node for "fill"
        Attr fillAttr = rect.GetAttributeNode("fill");
        Console.WriteLine($"Original fill: {fillAttr.NodeValue}");   // → green

        // 4. Change the attribute value using Attr.NodeValue
        fillAttr.NodeValue = "orange";

        // 5. (optional) write the modified SVG back to a file
        doc.Save("sample_modified.svg");
        Console.WriteLine($"Modified fill: {fillAttr.NodeValue}");
    }
}
