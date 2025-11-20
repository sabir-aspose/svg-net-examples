using System;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVGElement, SVGMetadataElement, etc.

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a <metadata> element.
        var doc = new SVGDocument("input.svg");

        // Find the first <metadata> element in the document.
        SVGMetadataElement metadata = doc.RootElement
                                         .Children
                                         .OfType<SVGMetadataElement>()
                                         .FirstOrDefault();

        if (metadata == null)
        {
            Console.WriteLine("No <metadata> element found.");
            return;
        }

        // 1. Print the base URI of the element.
        Console.WriteLine($"Base URI: {metadata.BaseURI}");

        // 2. List all attributes of the <metadata> element.
        foreach (var attr in metadata.Attributes)
            Console.WriteLine($"Attribute: {attr.Name} = {attr.Value}");

        // 3. Show how many child element nodes it contains.
        Console.WriteLine($"Child element count: {metadata.ChildElementCount}");

        // 4. If the metadata contains text nodes, output their text.
        foreach (var child in metadata.ChildNodes)
        {
            if (child.NodeType == NodeType.Text)   // Text node
                Console.WriteLine($"Metadata text: {child.NodeValue}");
        }
    }
}
