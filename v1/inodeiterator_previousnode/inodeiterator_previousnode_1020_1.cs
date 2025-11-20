using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class NodeIteratorDemo
{
    static void Main()
    {
        // 1. Load an SVG file (any valid SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. Create a NodeIterator for the whole document subtree.
        //    DocumentTraversal is part of Aspose.Svg.Dom.Traversal.
        DocumentTraversal traversal = doc.Traversal;
        INodeIterator iterator = traversal.CreateNodeIterator(
            root: doc.DocumentElement,          // start from the root element
            whatToShow: NodeFilter.SHOW_ALL,    // iterate over all node types
            filter: null,                       // no additional filter
            expandEntityReferences: false);

        // 3. Walk forward – NextNode() returns the first node on the first call.
        Console.WriteLine("Forward traversal:");
        Node node;
        while ((node = iterator.NextNode()) != null)
        {
            Console.WriteLine($"  {node.NodeName}");
        }

        // 4. Walk backward – PreviousNode() moves the iterator back.
        Console.WriteLine("\nBackward traversal:");
        while ((node = iterator.PreviousNode()) != null)
        {
            Console.WriteLine($"  {node.NodeName}");
        }

        // 5. Release resources.
        iterator.Detach();
    }
}
