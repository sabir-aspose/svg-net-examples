using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (constructor that takes a file path is part of Aspose.SVG)
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        var root = doc.RootElement;               // confirmed Node‑derived element

        // Retrieve an attribute node by its full name (e.g., "svg:fill")
        Attr attr = root.GetAttributeNode("svg:fill");   // GetAttributeNode(string) is documented

        if (attr != null)
        {
            // Full attribute name (including prefix)
            Console.WriteLine($"Name      : {attr.Name}");

            // Local part of the name – the part after the colon
            Console.WriteLine($"LocalName : {attr.LocalName}");

            // Attribute value
            Console.WriteLine($"Value     : {attr.Value}");
        }
        else
        {
            Console.WriteLine("Attribute 'svg:fill' not found on the root element.");
        }
    }
}
