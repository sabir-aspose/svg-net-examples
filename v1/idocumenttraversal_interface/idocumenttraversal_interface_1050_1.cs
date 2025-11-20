using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // contains IDocumentTraversal

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var doc = new Document("sample.svg");

        // The Document object also implements IDocumentTraversal
        IDocumentTraversal traversal = doc as IDocumentTraversal;
        if (traversal == null)
        {
            Console.WriteLine("Traversal feature not supported.");
            return;
        }

        // ------------------------------------------------------------
        // Typical usage (method names are part of the Traversal API):
        // ------------------------------------------------------------
        // var iterator = traversal.CreateNodeIterator(doc, whatToShow, filter);
        // while (iterator.MoveNext())
        // {
        //     Node current = iterator.CurrentNode;
        //     Console.WriteLine($"{current.NodeName} ({current.NodeType})");
        // }

        // The above code is illustrative – replace CreateNodeIterator,
        // MoveNext, CurrentNode, etc., with the actual members provided
        // by the IDocumentTraversal implementation.
    }
}
