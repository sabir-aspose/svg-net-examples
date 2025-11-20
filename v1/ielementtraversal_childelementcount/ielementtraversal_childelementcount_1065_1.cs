using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // IElementTraversal lives here

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with a real path or SVG string)
        var doc = new Document("sample.svg");

        // The document itself implements IElementTraversal, so we can read the count
        int rootChildCount = doc.ChildElementCount;
        Console.WriteLine($"Document has {rootChildCount} direct child element(s).");

        // Get the first element child (also part of IElementTraversal)
        Element firstChild = doc.FirstElementChild;
        if (firstChild != null)
        {
            // Cast the element to IElementTraversal to read its own child count
            var traversal = (IElementTraversal)firstChild;
            Console.WriteLine($"First child tag: <{firstChild.TagName}>");
            Console.WriteLine($"It contains {traversal.ChildElementCount} child element(s).");
        }
        else
        {
            Console.WriteLine("The document has no element children.");
        }
    }
}
