using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        Document doc = new Document("sample.svg");

        // Get the <svg> root element – it will be the walker's root
        Node svgRoot = doc.DocumentElement;   // Node is the base type for all DOM nodes

        // Create a TreeWalker that starts at the <svg> element
        ITreeWalker walker = doc.CreateTreeWalker(svgRoot);

        // The walker is already positioned on the root node.
        // Example: walk forward through the tree and print element names.
        Node current = walker.CurrentNode;    // CurrentNode is part of ITreeWalker
        while (current != null)
        {
            Console.WriteLine(current.NodeName);   // prints tag name (e.g., "svg", "rect", …)

            // Move to the next node in document order.
            // NextNode() is the standard TreeWalker method.
            current = walker.NextNode();
        }
    }
}
