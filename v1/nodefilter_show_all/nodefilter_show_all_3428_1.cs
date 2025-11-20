using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class ShowAllDemo
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Create a TreeWalker that starts at the document root.
        //    The TreeWalker constructor (shown here for illustration) accepts
        //    the root node, the WhatToShow mask and an optional filter.
        ITraversal walker = doc.CreateTreeWalker(
            root: doc.Root,                     // start node
            whatToShow: NodeFilter.SHOW_ALL,    // show every node type
            filter: null);                      // no additional filter

        // 3. Walk the tree and print each node’s type and name.
        for (Node node = walker.CurrentNode; node != null; node = walker.NextNode())
        {
            Console.WriteLine($"{node.NodeType}: {node.NodeName}");
        }
    }
}
