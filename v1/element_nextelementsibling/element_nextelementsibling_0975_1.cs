using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        Document svgDoc = new Document("sample.svg");

        // Get the first top‑level element of the document.
        // (RootElement is the <svg> element; its first child is a sibling we can start from.)
        Element first = svgDoc.RootElement.FirstElementChild;

        // Use NextElementSibling to obtain the element that follows 'first'.
        Element second = first.NextElementSibling;

        if (second != null)
        {
            // NodeName is a confirmed property – it gives the tag name (e.g., "rect", "circle").
            Console.WriteLine($"The next sibling is a <{second.NodeName}> element.");
        }
        else
        {
            Console.WriteLine("The first element has no next element sibling.");
        }
    }
}
