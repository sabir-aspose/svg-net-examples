using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (or create one on‑the‑fly)
        var doc = new Document("sample.svg");               // <-- replace with your file path

        // 2. The root <svg> element implements IParentNode → we can get its children
        var root = doc.RootElement;                         // type: SvgSvgElement
        var firstChild = root.FirstElementChild;            // first child that is an element

        // 3. Cast the child to INonDocumentTypeChildNode to use sibling navigation
        if (firstChild is INonDocumentTypeChildNode navNode)
        {
            // Show the tag name of the current element
            Console.WriteLine($"Current element: <{firstChild.NodeName}>");

            // 4. Next element sibling (skips text/comments)
            var next = navNode.NextElementSibling;
            if (next != null)
                Console.WriteLine($"Next element sibling: <{next.NodeName}>");
            else
                Console.WriteLine("No next element sibling.");

            // 5. Previous element sibling (if any)
            var prev = navNode.PreviousElementSibling;
            if (prev != null)
                Console.WriteLine($"Previous element sibling: <{prev.NodeName}>");
            else
                Console.WriteLine("No previous element sibling.");
        }
    }
}
