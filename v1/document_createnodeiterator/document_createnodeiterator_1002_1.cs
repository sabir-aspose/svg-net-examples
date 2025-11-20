using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        Document doc = new Document("sample.svg");

        // 2. Obtain the traversal helper from the document
        //    (the property name is `Traversal` in Aspose.SVG)
        ITraversal traversal = doc.Traversal;

        // 3. Create a node iterator that will walk the whole document subtree.
        //    No filter is supplied (null) – every node will be visited.
        INodeIterator iterator = traversal.CreateNodeIterator(
            root: doc.DocumentElement,   // start from the <svg> element
            filter: null,                // no filtering
            expandEntityReferences: true);

        // 4. Walk the nodes – here we simply print each node’s name.
        Node node;
        while ((node = iterator.NextNode()) != null)
        {
            Console.WriteLine($"{node.NodeName} ({node.NodeType})");
        }

        // 5. When finished, release resources (optional but recommended)
        iterator.Detach();
    }
}
