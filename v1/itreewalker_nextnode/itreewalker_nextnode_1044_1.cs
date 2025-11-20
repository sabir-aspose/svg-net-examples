using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new SVGDocument("sample.svg");

        // Obtain the root element (the <svg> node)
        Node root = doc.RootElement;

        // Create a TreeWalker that starts at the root.
        // The exact factory method is not shown in the reference,
        // so replace the placeholder with the real API you have
        // (e.g., doc.CreateTreeWalker(root, whatToShow, filter)).
        ITreeWalker walker = doc.CreateTreeWalker(root, NodeFilter.SHOW_ALL, null);

        // Walk forward through the document
        Node node;
        while ((node = walker.NextNode()) != null)
        {
            Console.WriteLine($"{node.NodeName}  (type: {node.NodeType})");
        }
    }
}
