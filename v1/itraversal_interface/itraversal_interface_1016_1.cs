using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // ITraversal lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Obtain the traversal helper from the document
        DocumentTraversal traversal = doc.Traversal;

        // 3. Create a node iterator that will walk the whole document tree
        //    (the iterator implements ITraversal)
        ITraversal iterator = traversal.CreateNodeIterator(
            root: doc.DocumentElement,   // start node
            whatToShow: NodeFilter.SHOW_ALL, // visit every node type
            filter: null);               // no additional filter

        // 4. Walk through the nodes
        while (iterator.MoveNext())
        {
            var node = iterator.Current;
            Console.WriteLine($"{node.NodeName} ({node.NodeType})");
        }
    }
}
