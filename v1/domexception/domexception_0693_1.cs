using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (replace with a real file if needed)
        var doc = new SVGDocument();

        try
        {
            // Attempt to retrieve a node that does not exist – this will throw a DOMException
            var missing = doc.GetElementById("non‑existent-id");
            if (missing == null)
                throw new DOMException(DOMException.NOT_FOUND_ERR, "Node with the given ID was not found.");
        }
        catch (DOMException ex)
        {
            Console.WriteLine($"DOMException caught:");
            Console.WriteLine($"  Name   : {ex.Name}");
            Console.WriteLine($"  Code   : {ex.Code}");
            Console.WriteLine($"  Message: {ex.Message}");

            // Example of handling a specific error code
            if (ex.Code == DOMException.NOT_FOUND_ERR)
                Console.WriteLine("Handle missing node gracefully.");
        }
    }
}
