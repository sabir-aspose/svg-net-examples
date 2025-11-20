using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new empty one)
        var doc = new SVGDocument();               // empty document

        // -------------------------------------------------
        // 1. Create a DocumentFragment
        // -------------------------------------------------
        var fragment = new DocumentFragment();

        // 2. Add a simple element to the fragment
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        circle.SetAttribute("fill", "red");
        fragment.AppendChild(circle);

        // 3. Verify the node type using the constant
        Console.WriteLine($"Fragment.NodeType = {fragment.NodeType}");
        Console.WriteLine($"Is DocumentFragment? {fragment.NodeType == Node.DOCUMENT_FRAGMENT_NODE}");

        // 4. Insert the fragment into the document’s root <svg> element
        doc.DocumentElement.AppendChild(fragment);

        // 5. Save the result
        doc.Save("output.svg");
        Console.WriteLine("Saved output.svg");
    }
}
