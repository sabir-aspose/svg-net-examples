using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class LookupPrefixDemo
{
    static void Main()
    {
        // 1. Load a simple SVG that declares a custom namespace with a prefix.
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg'
             xmlns:custom='http://example.com/custom'
             width='100' height='100'>
            <custom:rect x='10' y='10' width='80' height='80' fill='orange'/>
        </svg>";

        // Parse the SVG string into a Document.
        var document = new Document(svgContent);

        // 2. Get the <custom:rect> element (the first child of the root).
        Element rect = (Element)document.RootElement.FirstElementChild;

        // 3. Ask the node for the prefix bound to the custom namespace URI.
        string nsUri = "http://example.com/custom";
        string prefix = rect.LookupPrefix(nsUri);

        // 4. Output the result.
        Console.WriteLine($"Namespace URI: {nsUri}");
        Console.WriteLine($"Prefix found on <custom:rect>: {prefix ?? "(none)"}");
    }
}
