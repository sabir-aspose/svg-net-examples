using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // IElementTraversal lives here

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new Document("sample.svg");

        // Get the first child element of the document (e.g. <svg> or the first <g>, <path>, …)
        Element first = doc.FirstElementChild;   // IElementTraversal.FirstElementChild

        if (first == null)
        {
            Console.WriteLine("The document contains no element nodes.");
            return;
        }

        Console.WriteLine($"First element: {first.NodeName}");

        // Use NextElementSibling to obtain the element that follows the first one
        Element next = first.NextElementSibling; // IElementTraversal.NextElementSibling

        if (next != null)
            Console.WriteLine($"Next sibling element: {next.NodeName}");
        else
            Console.WriteLine("The first element has no next sibling.");
    }
}
