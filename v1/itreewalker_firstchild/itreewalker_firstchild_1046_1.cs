using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document
        SvgDocument doc = new SvgDocument("sample.svg");

        // Create a TreeWalker that shows all node types (no filter)
        // The root of the walk is the document element (<svg>)
        ITreeWalker walker = doc.CreateTreeWalker(
            doc.RootElement,               // root node for the walk
            NodeFilter.SHOW_ALL,           // whatToShow – accept every node
            null);                         // no custom filter

        // The walker starts positioned on the root node
        Console.WriteLine("Current node: " + walker.CurrentNode.NodeName); // <svg>

        // Move to the first visible child of <svg>
        Node firstChild = walker.FirstChild();

        if (firstChild != null)
        {
            Console.WriteLine("First child node: " + firstChild.NodeName);
            // You can continue walking from here, e.g.:
            // Node next = walker.NextSibling();
        }
        else
        {
            Console.WriteLine("The current node has no visible children.");
        }
    }
}
