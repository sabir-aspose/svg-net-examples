using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom;                 // DOM classes
using Aspose.Svg.Dom.Traversal;       // ITreeWalker, IDocumentTraversal

class TreeWalkerDemo
{
    static void Main()
    {
        // 1. Load an SVG document
        Document doc = new Document("sample.svg");

        // 2. Obtain the document‑level traversal interface
        IDocumentTraversal traversal = (IDocumentTraversal)doc;

        // 3. Choose a node that will be the root of the walk.
        //    Here we use the document element (<svg>).
        Node rootNode = doc.DocumentElement;   // never null for a valid SVG

        // 4. Create the TreeWalker
        ITreeWalker walker = traversal.CreateTreeWalker(rootNode);

        // 5. The walker is positioned on the root node initially
        Console.WriteLine("Current node: " + walker.CurrentNode.NodeName);

        // 6. Move to the parent of the current node (will be null because
        //    we are already at the root of the walk)
        Node parent = walker.ParentNode();
        Console.WriteLine("Parent node: " + (parent == null ? "null" : parent.NodeName));

        // 7. Example of moving down the tree:
        //    (first child, next sibling, etc. are available on ITreeWalker;
        //    here we just show the API call signatures)
        // Node firstChild = walker.FirstChild();   // would move to first visible child
        // Node next = walker.NextSibling();        // would move to next visible sibling
    }
}
