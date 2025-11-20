using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any small SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. Obtain the root element – this will be the walker’s root node
        Node root = doc.DocumentElement;

        // 3. Create a TreeWalker that starts at the root.
        //    The constructor signature is (Node root, uint whatToShow, INodeFilter filter)
        //    Passing 0xffffffff for whatToShow means “show all node types”, and null filter.
        ITreeWalker walker = doc.CreateTreeWalker(root, 0xffffffff, null);

        // 4. Move to the last visible child of the root
        Node lastChild = walker.LastChild();

        // 5. Output the result
        if (lastChild != null)
        {
            Console.WriteLine($"Last child node name: {lastChild.NodeName}");
        }
        else
        {
            Console.WriteLine("The root node has no visible children.");
        }
    }
}
