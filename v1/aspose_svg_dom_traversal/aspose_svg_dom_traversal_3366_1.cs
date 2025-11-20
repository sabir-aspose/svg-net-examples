using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // <-- the traversal namespace

class SvgTraversalDemo
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new Document("sample.svg");

        // 2. Get the traversal interface from the document
        //    Document implements IDocumentTraversal, so a simple cast works.
        IDocumentTraversal traversal = doc as IDocumentTraversal;
        if (traversal == null)
        {
            Console.WriteLine("The loaded document does not support traversal.");
            return;
        }

        // 3. Create a node iterator / tree walker (example placeholder)
        //    The actual method names are defined in IDocumentTraversal, e.g.
        //    var iterator = traversal.CreateNodeIterator(rootNode, whatToShow, filter);
        //    while (iterator.MoveNext())
        //    {
        //        var current = iterator.Current;
        //        Console.WriteLine($"{current.NodeName} ({current.NodeType})");
        //    }

        // Since the concrete method signatures are not part of the extracted context,
        // the code above is left as a comment to illustrate where traversal would occur.
        Console.WriteLine("Traversal interface obtained – use its iterator/tree‑walker methods here.");
    }
}
