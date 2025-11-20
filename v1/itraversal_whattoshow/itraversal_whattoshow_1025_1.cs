using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Get the traversal object (implements ITraversal)
        ITraversal traversal = doc.Traversal;

        // 3. Show only element nodes (the DOM spec uses bit‑flags;
        //    0x00000001 corresponds to SHOW_ELEMENT)
        traversal.WhatToShow = 0x00000001;

        // 4. Create a NodeIterator that starts at the document root
        //    (the filter argument is null because we already filtered
        //    with WhatToShow)
        NodeIterator iterator = traversal.CreateNodeIterator(
            traversal.Root,          // start node
            traversal.WhatToShow,    // node types to expose
            null,                    // no additional filter
            false);                  // entityReferenceExpansion – not used here

        // 5. Walk through the selected nodes
        for (Node node = iterator.NextNode(); node != null; node = iterator.NextNode())
        {
            Console.WriteLine($"{node.NodeName} – {node.NodeType}");
        }
    }
}
