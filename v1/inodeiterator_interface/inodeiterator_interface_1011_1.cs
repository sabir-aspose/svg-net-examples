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

        // Get the traversal object from the document
        ITraversal traversal = doc.Traversal;

        // Create a NodeIterator that will walk the whole document subtree,
        // starting from the document element. No filter is supplied (null).
        INodeIterator iterator = traversal.CreateNodeIterator(
            doc.DocumentElement,   // reference node – start point
            NodeFilterShow.All,    // what node types to show (all)
            null,                  // no custom INodeFilter
            false);                // expandEntityReferences – not used for SVG

        // Walk through the nodes
        Node node;
        while ((node = iterator.NextNode()) != null)
        {
            // Example: print the node name and its reference node
            Console.WriteLine($"{node.NodeName} (ref: {iterator.ReferenceNode.NodeName})");
        }

        // Release resources
        iterator.Detach();
    }
}
