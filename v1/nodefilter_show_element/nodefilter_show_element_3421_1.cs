using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class ShowOnlyElements
{
    // Custom filter that accepts only nodes allowed by the mask.
    class ElementOnlyFilter : NodeFilter
    {
        // The mask we want to apply – only element nodes.
        private readonly long _mask = NodeFilter.SHOW_ELEMENT;

        public override short AcceptNode(Node node)
        {
            // Node.NodeType is defined by the DOM; element nodes have the value 1.
            // If the node matches the mask we accept it, otherwise we reject it.
            return (node.NodeType == 1 && (_mask & NodeFilter.SHOW_ELEMENT) != 0)
                ? FILTER_ACCEPT
                : FILTER_REJECT;
        }
    }

    static void Main()
    {
        // Load an SVG document.
        var doc = new SvgDocument("sample.svg");

        // Create a TreeWalker that starts at the document element.
        // (The constructor signature is not shown in the docs, but the idea is the same:
        //   new TreeWalker(rootNode, whatToShow, filter); )
        var walker = new TreeWalker(
            doc.RootElement,               // start node
            NodeFilter.SHOW_ELEMENT,      // whatToShow mask
            new ElementOnlyFilter());      // our filter

        // Walk through the tree and print the name of each element node.
        for (Node n = walker.CurrentNode; n != null; n = walker.NextNode())
        {
            Console.WriteLine(((Element)n).TagName);
        }
    }
}
