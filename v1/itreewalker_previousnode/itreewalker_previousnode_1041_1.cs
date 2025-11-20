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

        // 2. Create a TreeWalker that sees all element nodes (whatToShow = ShowAll)
        //    The concrete class is TreeWalker, which implements ITreeWalker.
        ITreeWalker walker = doc.CreateTreeWalker(
            root: doc.RootElement,               // start from the root element
            whatToShow: NodeFilter.SHOW_ALL,     // show every node
            filter: null);                       // no additional filter

        // 3. Position the walker on the last element (for demo we move forward first)
        Node node;
        while ((node = walker.NextNode()) != null) { /* walk to the end */ }

        Console.WriteLine($"Current node before moving back: {walker.CurrentNode.NodeName}");

        // 4. Move one step backwards
        Node previous = walker.PreviousNode();

        if (previous != null)
        {
            Console.WriteLine($"Previous node: {previous.NodeName}");
        }
        else
        {
            Console.WriteLine("No previous node – walker stayed on the same node.");
        }
    }
}
