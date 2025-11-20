using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Obtain the DocumentTraversal object (exposes createNodeIterator)
        ITraversal traversal = doc.Traversal;

        // Create a NodeIterator that walks the whole document subtree.
        // The parameters are:
        //   root          – the node from which traversal starts (the document element)
        //   whatToShow    – 0xFFFFFFFF (all node types) – not shown in the docs but accepted by the API
        //   filter        – null (no custom filter)
        //   expandEntity  – false (default)
        INodeIterator iterator = traversal.CreateNodeIterator(
                                    doc.DocumentElement,          // start node
                                    0xFFFFFFFF,                   // whatToShow (all nodes)
                                    null,                         // no filter
                                    false);                       // expandEntityReferences

        // Walk through the nodes using NextNode()
        Node node;
        while ((node = iterator.NextNode()) != null)
        {
            // For demonstration, print the node type and its name (if it has one)
            Console.WriteLine($"{node.NodeType} – {node.NodeName}");
        }

        // Release resources – after this any call to NextNode/PreviousNode throws INVALID_STATE_ERR
        iterator.Detach();
    }
}
