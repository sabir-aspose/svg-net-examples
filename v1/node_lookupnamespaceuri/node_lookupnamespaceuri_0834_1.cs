using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        Element root = doc.RootElement;   // Node is the base class of Element

        // 1️⃣ Resolve the standard "svg" prefix
        string svgNs = root.LookupNamespaceURI("svg");
        Console.WriteLine($"Prefix 'svg' → Namespace URI: {svgNs}");

        // 2️⃣ Resolve a custom prefix (e.g., "xlink")
        string xlinkNs = root.LookupNamespaceURI("xlink");
        Console.WriteLine($"Prefix 'xlink' → Namespace URI: {xlinkNs}");

        // 3️⃣ Try a prefix that does not exist – returns null
        string unknownNs = root.LookupNamespaceURI("foo");
        Console.WriteLine($"Prefix 'foo' → Namespace URI: {(unknownNs ?? "null")}");
    }
}
