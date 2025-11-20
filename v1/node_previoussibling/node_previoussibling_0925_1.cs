using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");   // <-- replace with your file path

        // Find a specific element – for example, the second <circle>
        // (Assume the document has at least two <circle> elements)
        var circles = doc.GetElementsByTagName("circle");
        if (circles.Count < 2) return;

        // The node we are interested in
        Node current = circles[1];   // second <circle>

        // Get the node that precedes it in the same parent
        Node previous = current.PreviousSibling;

        if (previous != null && previous is SvgElement prevElem)
        {
            Console.WriteLine($"Previous sibling tag: {prevElem.TagName}");
            // Example: change an attribute of the previous sibling
            prevElem.SetAttribute("stroke", "red");
        }
        else
        {
            Console.WriteLine("The current node has no previous sibling.");
        }

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
