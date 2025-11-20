using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class TreeWalkerDemo
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Obtain the traversal object from the document
        //    (DocumentTraversal implements ITraversal and creates walkers)
        var traversal = doc.Traversal;

        // 3. Create a TreeWalker that starts at the document element
        //    Show only element nodes (whatToShow = NodeFilter.SHOW_ELEMENT)
        ITreeWalker walker = traversal.CreateTreeWalker(
            doc.DocumentElement,               // root of the walk
            NodeFilter.SHOW_ELEMENT,           // whatToShow flags
            null);                             // no custom filter

        // 4. Walk the tree depth‑first, printing each element name
        PrintNode(walker.CurrentNode);               // start node

        while (walker.FirstChild() != null)           // go down
        {
            PrintNode(walker.CurrentNode);
            // descend as far as possible
            while (walker.FirstChild() != null)
                PrintNode(walker.CurrentNode);
        }

        // 5. Backtrack using parent / sibling moves
        while (walker.ParentNode() != null)
        {
            // after moving to the parent, try the next sibling
            if (walker.NextSibling() != null)
                PrintNode(walker.CurrentNode);
        }
    }

    static void PrintNode(Node node)
    {
        // All nodes we visit are elements, so we can safely cast
        var element = (Element)node;
        Console.WriteLine($"<{element.TagName}>");
    }
}
