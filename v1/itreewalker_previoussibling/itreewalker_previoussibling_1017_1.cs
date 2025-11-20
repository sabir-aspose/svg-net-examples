using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Create a TreeWalker that shows all element nodes (no filter)
        ITreeWalker walker = doc.CreateTreeWalker(
            doc.RootElement,                     // root of the walk
            NodeFilter.SHOW_ELEMENT,             // whatToShow flag
            null);                               // no custom filter

        // Position the walker on the first child of <svg>
        walker.CurrentNode = walker.FirstChild();

        // Move to the next sibling (if any) just to have a starting point
        Node next = walker.NextSibling();   // could be null

        // Now step back to the previous sibling
        Node previous = walker.PreviousSibling();

        if (previous != null)
        {
            Console.WriteLine($"Previous sibling tag: {previous.NodeName}");
        }
        else
        {
            Console.WriteLine("No previous visible sibling – walker stayed on the same node.");
        }
    }
}
