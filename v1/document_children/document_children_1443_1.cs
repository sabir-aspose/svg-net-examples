using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // only needed if you want traversal helpers

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG)
        var doc = new Document("sample.svg");   // Document implements IDocumentTraversal

        // Get the collection of direct child elements of the document
        HTMLCollection children = doc.Children;

        Console.WriteLine($"Document has {children.Length} child element(s).");

        // Iterate through the collection and print each element's tag name
        for (int i = 0; i < children.Length; i++)
        {
            // Each item is an Element (derived from Node)
            var element = children.Item(i);
            Console.WriteLine($"Child #{i + 1}: <{element.NodeName}>");
        }
    }
}
