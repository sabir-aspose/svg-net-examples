using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. Create a NodeIterator that walks the whole document subtree.
        //    The iterator is created through DocumentTraversal (DOM Level 2).
        //    – referenceNode : the node from which the traversal starts (the root element)
        //    – whatToShow    : show all node types (NodeFilter.SHOW_ALL)
        //    – filter        : no custom filter (null)
        //    – expandEntityReferences : true (standard behaviour)
        INodeIterator iterator = doc.Traversal.CreateNodeIterator(
            doc.RootElement,
            NodeFilter.SHOW_ALL,
            null,
            true);

        // 3. Walk forward through the document.
        Node n;
        while ((n = iterator.NextNode()) != null)
        {
            // The iterator's ReferenceNode now points to the node that was just returned.
            Node current = iterator.ReferenceNode;

            // Print the node name (e.g., "svg", "g", "path", …)
            Console.WriteLine(current.NodeName);
        }

        // 4. Release resources – the iterator becomes invalid after Detach().
        iterator.Detach();
    }
}
