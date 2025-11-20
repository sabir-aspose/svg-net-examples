using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // IElementTraversal lives here

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with a real path or SVG string)
        Document svgDoc = new Document("sample.svg");

        // Treat the document as an IElementTraversal object
        IElementTraversal traversal = svgDoc;

        // Get the last top‑level element in the document
        Element lastTopLevel = traversal.LastElementChild;

        if (lastTopLevel != null)
        {
            Console.WriteLine("Last top‑level element: " + lastTopLevel.LocalName);
            // Example: walk backwards through its sibling chain
            while (lastTopLevel != null)
            {
                Console.WriteLine("  -> " + lastTopLevel.LocalName);
                // IElementTraversal also provides PreviousElementSibling
                lastTopLevel = ((IElementTraversal)lastTopLevel).PreviousElementSibling;
            }
        }
        else
        {
            Console.WriteLine("The SVG document has no element children.");
        }
    }
}
