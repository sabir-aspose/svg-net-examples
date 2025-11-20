using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new Document("sample.svg");

        // The document itself is a Node; its NodeType tells us the kind of node it is
        ushort docNodeType = doc.NodeType;
        Console.WriteLine($"Document.NodeType = {docNodeType}");

        // Get the root <svg> element and inspect its NodeType
        Node root = doc.DocumentElement;          // root is also a Node
        Console.WriteLine($"Root element name = {root.NodeName}");
        Console.WriteLine($"Root.NodeType = {root.NodeType}");

        // Example of checking the type code (0 = unknown, 1 = element, 3 = text, etc.)
        // (Exact numeric meanings are defined by the SVG DOM spec.)
        if (root.NodeType == 1)   // 1 = ELEMENT_NODE in the DOM spec
        {
            Console.WriteLine("Root is an element node.");
        }
    }
}
