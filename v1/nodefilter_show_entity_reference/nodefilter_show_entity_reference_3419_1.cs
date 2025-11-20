using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class ShowEntityReferenceDemo
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. Build the whatToShow mask:
        //    – SHOW_ELEMENT  : we want normal elements
        //    – SHOW_ENTITY_REFERENCE : we also want EntityReference nodes
        long whatToShow = NodeFilter.SHOW_ELEMENT | NodeFilter.SHOW_ENTITY_REFERENCE;

        // 3. Create a simple filter that accepts everything (optional)
        INodeFilter acceptAll = new AcceptAllFilter();

        // 4. Create the iterator.
        //    The overload used here is the one that accepts:
        //    (root node, whatToShow mask, filter, expandEntityReferences)
        INodeIterator iterator = doc.CreateNodeIterator(
                                    doc.RootElement,   // start from the document element
                                    whatToShow,
                                    acceptAll,
                                    expandEntityReferences: false); // keep EntityReference nodes un‑expanded

        // 5. Control whether children of an EntityReference are visible.
        //    False → children are hidden (the default behaviour for this demo).
        iterator.PointerBeforeReferenceNode = false;

        // 6. Walk the tree and print each node’s type.
        for (Node n = iterator.NextNode(); n != null; n = iterator.NextNode())
        {
            Console.WriteLine($"{n.NodeName} ({n.NodeType})");
        }
    }

    // Simple filter that accepts every node.
    private class AcceptAllFilter : NodeFilter
    {
        public override short AcceptNode(Node node) => FILTER_ACCEPT;
    }
}
