using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own SVG file)
        var doc = new SVGDocument("sample.svg");

        // Create a NodeIterator that walks all descendant nodes of the root element.
        // The exact factory method may differ – the important part is that we obtain
        // an INodeIterator instance.
        INodeIterator iterator = doc.CreateNodeIterator(
            doc.RootElement,               // reference node
            NodeFilter.SHOW_ALL,           // what nodes to show
            null,                          // no custom filter
            false);                        // expand entity references (not used here)

        // Iterate forward through the node set
        Node node;
        while ((node = iterator.NextNode()) != null)
        {
            Console.WriteLine($"Visited node: {node.NodeName}");
        }

        // Release the iterator – after this any call to NextNode/PreviousNode will fail
        iterator.Detach();

        // Uncommenting the line below would raise INVALID_STATE_ERR
        // var shouldFail = iterator.NextNode();
    }
}
