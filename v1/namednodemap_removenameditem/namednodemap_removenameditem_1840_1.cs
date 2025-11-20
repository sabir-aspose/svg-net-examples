using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument(@"example.svg");   // <-- your SVG file

        // Get the root <svg> element
        var root = doc.RootElement;                  // type: SvgSvgElement

        // The element’s attributes are exposed as a NamedNodeMap
        NamedNodeMap attributes = root.Attributes;

        // Show the attribute that will be removed (if it exists)
        var fillAttr = attributes.GetNamedItem("fill") as Attr;
        Console.WriteLine($"Before removal: fill = {fillAttr?.Value}");

        // Remove the attribute named "fill"
        Attr removed = attributes.RemoveNamedItem("fill");

        // Verify that it is gone
        Console.WriteLine($"Removed attribute: {removed?.Name} = {removed?.Value}");
        Console.WriteLine($"After removal: fill exists? {attributes.GetNamedItem("fill") != null}");

        // (Optional) Save the modified SVG
        doc.Save("example_modified.svg");
    }
}
