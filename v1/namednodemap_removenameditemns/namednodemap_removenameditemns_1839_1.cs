using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument(@"sample.svg");

        // Get the first <rect> element (any element works)
        var rect = (SvgRectElement)doc.GetElementsByTagName("rect")[0];

        // The rectangle has an attribute in the SVG namespace, e.g. fill="red"
        // Remove that attribute using its namespace URI and local name
        string svgNs = "http://www.w3.org/2000/svg";   // SVG namespace
        string localName = "fill";

        // The attribute map of the element
        NamedNodeMap attrs = rect.Attributes;

        // Optional: verify the attribute exists before removal
        var attr = attrs.GetNamedItemNS(svgNs, localName);
        Console.WriteLine($"Before removal: {attr?.Value}");

        // Remove the attribute
        Attr removed = attrs.RemoveNamedItemNS(svgNs, localName);
        Console.WriteLine($"Removed attribute: {removed?.Name} = {removed?.Value}");

        // Save the modified SVG (the <rect> now has no fill attribute)
        doc.Save(@"sample_modified.svg");
    }
}
