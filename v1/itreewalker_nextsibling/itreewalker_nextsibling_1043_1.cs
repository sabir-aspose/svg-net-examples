using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Obtain the root element – the starting point for the walker
        Node root = doc.RootElement;

        // Create a TreeWalker that shows all nodes (no filter)
        // (CreateTreeWalker is the standard DOM method; the walker implements ITreeWalker)
        ITreeWalker walker = doc.CreateTreeWalker(root, whatToShow: 0xFFFFFFFF, filter: null);

        // The walker is now positioned on the root node
        Console.WriteLine($"Current node: {walker.CurrentNode.NodeName}");

        // Move to the next sibling of the root (if any)
        Node next = walker.NextSibling();

        if (next != null)
        {
            Console.WriteLine($"Next sibling node: {next.NodeName}");
        }
        else
        {
            Console.WriteLine("The current node has no visible next sibling.");
        }
    }
}
