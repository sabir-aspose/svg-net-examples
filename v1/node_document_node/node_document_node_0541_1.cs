using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new Document("sample.svg");

        // The root of the DOM tree is the document node itself
        Node root = doc;

        // Example of a typical check (requires NodeType and DOCUMENT_NODE to exist)
        // if (root.NodeType == Node.DOCUMENT_NODE)
        // {
        //     Console.WriteLine("This node is the document node.");
        // }

        // Since the constant is not documented, we simply output the type name
        Console.WriteLine($"Root node class: {root.GetType().Name}");
    }
}
