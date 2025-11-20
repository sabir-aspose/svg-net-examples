using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG that contains an entity reference can be used)
        var doc = new SvgDocument("sample.svg");

        // Create a NodeIterator that walks the whole document subtree.
        // The DocumentTraversal class is part of Aspose.Svg and provides createNodeIterator().
        INodeIterator iterator = doc.Traversal.CreateNodeIterator(
            root: doc.RootElement,          // start node
            whatToShow: NodeFilter.SHOW_ALL, // show every node type
            filter: null);                  // no additional filter

        // -------------------------------------------------
        // 1️⃣  Hide the children of entity‑reference nodes
        // -------------------------------------------------
        iterator.PointerBeforeReferenceNode = false;

        Console.WriteLine("=== Nodes when children of entity references are hidden ===");
        PrintAllNodes(iterator);

        // -------------------------------------------------
        // 2️⃣  Show the children of entity‑reference nodes
        // -------------------------------------------------
        // Reset the iterator (detach and create a new one) – otherwise the iterator is in an
        // INVALID state after the first walk.
        iterator.Detach();
        iterator = doc.Traversal.CreateNodeIterator(
            root: doc.RootElement,
            whatToShow: NodeFilter.SHOW_ALL,
            filter: null);

        iterator.PointerBeforeReferenceNode = true;

        Console.WriteLine("\n=== Nodes when children of entity references are visible ===");
        PrintAllNodes(iterator);

        // Clean up
        iterator.Detach();
    }

    // Helper that walks the iterator and prints each node’s name.
    static void PrintAllNodes(INodeIterator it)
    {
        Node node;
        while ((node = it.NextNode()) != null)
        {
            Console.WriteLine($"{node.NodeName} (type: {node.NodeType})");
        }
    }
}
