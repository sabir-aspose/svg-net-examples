using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Dom;            // DOM types (Document, SVGSVGElement, etc.)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (the Document constructor is part of Aspose.SVG)
        var doc = new Document("sample.svg");

        // 2. The root element of the document is an SVGSVGElement
        SVGSVGElement root = (SVGSVGElement)doc.RootElement;

        // 3. Print the document’s base URI
        Console.WriteLine($"Base URI: {root.BaseURI}");

        // 4. Enumerate all attributes of the <svg> element
        foreach (var attr in root.Attributes)
        {
            // NamedNodeMap entries expose Name and Value
            Console.WriteLine($"{attr.Name} = {attr.Value}");
        }
    }
}
