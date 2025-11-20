using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Create a TreeWalker that sees every node (whatToShow = ShowAll)
        // (The CreateTreeWalker method is part of the SVGDocument API.)
        ITreeWalker walker = doc.CreateTreeWalker(
            doc.RootElement,               // root of the traversal
            NodeFilter.ShowAll,            // whatToShow flag
            null);                         // no custom filter

        // The walker starts at the root element
        Console.WriteLine("Start node: " + walker.CurrentNode.NodeName);

        // Move to the first child (if any)
        Node child = walker.NextNode();
        if (child != null)
        {
            Console.WriteLine("After NextNode -> " + walker.CurrentNode.NodeName);
        }

        // Jump to a specific node manually (e.g., the document element)
        walker.CurrentNode = doc.RootElement;
        Console.WriteLine("Manually set CurrentNode -> " + walker.CurrentNode.NodeName);

        // Move to the parent of the current node (will be null because we are at the root)
        Node parent = walker.ParentNode();
        Console.WriteLine("ParentNode returned: " + (parent == null ? "null" : parent.NodeName));
    }
}
