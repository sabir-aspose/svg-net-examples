using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Dom;            // DOM classes (Element, Attr, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SvgDocument("sample.svg");

        // Get the first element in the document (for demo purposes)
        var element = doc.RootElement;               // type: Element

        // The element’s attributes are exposed as a NamedNodeMap
        NamedNodeMap attrs = element.Attributes;     // type: NamedNodeMap

        // Retrieve a specific attribute by name, e.g. the "fill" attribute
        Attr fillAttr = attrs.GetNamedItem("fill");

        if (fillAttr != null)
        {
            Console.WriteLine($"fill = {fillAttr.Value}");
        }
        else
        {
            Console.WriteLine("The element does not have a 'fill' attribute.");
        }
    }
}
