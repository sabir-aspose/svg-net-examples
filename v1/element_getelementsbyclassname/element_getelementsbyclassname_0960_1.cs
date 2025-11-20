using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // contains Element, HTMLCollection, etc.

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new SVGDocument("sample.svg");

        // Get all elements that have the class "highlight"
        // (searches the whole document because we call it on the document root)
        HTMLCollection highlighted = doc.GetElementsByClassName("highlight");

        // Enumerate the collection
        foreach (Node node in highlighted)
        {
            // Each item is an Element; we can safely cast
            Element el = (Element)node;
            Console.WriteLine($"Found <{el.NodeName}> with class \"highlight\"");
        }

        // (optional) Save the unchanged document
        doc.Save("sample_out.svg");
    }
}
