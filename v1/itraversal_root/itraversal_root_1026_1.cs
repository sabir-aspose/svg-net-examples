using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Create a traversal (NodeIterator) that will walk the whole document.
        // DocumentTraversal is the DOM entry point for creating traversals.
        // The created iterator implements ITraversal.
        ITraversal traversal = doc.Traversal.CreateNodeIterator(
            doc.RootElement,               // the root node for the iterator
            WhatToShow.All,                // show all node types
            null);                         // no custom filter

        // ---- the API element we are interested in ----
        // Get the root node that the iterator was built around
        Node rootNode = traversal.Root;

        // Simple verification – print the node type/name
        Console.WriteLine($"Root node type: {rootNode.NodeType}");
        // If you need the element name (e.g., "svg")
        if (rootNode is Element element)
            Console.WriteLine($"Root element name: {element.TagName}");
    }
}
