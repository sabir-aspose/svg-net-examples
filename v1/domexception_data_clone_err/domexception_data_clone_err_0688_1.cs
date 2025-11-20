using System;
using Aspose.Svg;          // top‑level namespace
using Aspose.Svg.Dom;      // DOM classes (DOMException, Document, etc.)

class Program
{
    static void Main()
    {
        // Load a simple SVG document (any valid SVG will do)
        var doc = new Document("sample.svg");

        // Get the root <svg> element – this node can be cloned
        var root = doc.DocumentElement;

        try
        {
            // Attempt to clone the node (deep = true)
            var clone = root.CloneNode(true);
            Console.WriteLine("Clone succeeded.");
        }
        catch (DOMException ex) when (ex.Code == DOMException.DATA_CLONE_ERR)
        {
            // This block runs only when the clone operation fails
            Console.WriteLine($"Clone failed – DATA_CLONE_ERR (code {ex.Code})");
        }
        catch (DOMException ex)
        {
            // Other DOM‑related errors
            Console.WriteLine($"DOMException: {ex.Message} (code {ex.Code})");
        }
    }
}
