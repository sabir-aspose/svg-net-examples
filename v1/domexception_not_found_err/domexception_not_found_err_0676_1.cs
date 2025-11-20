using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Dom;           // DOMException, Document, etc.

class NotFoundDemo
{
    static void Main()
    {
        // Load a simple SVG document (replace with your own file if needed)
        var doc = new Document("sample.svg");

        try
        {
            // Attempt to retrieve an element that does NOT exist
            // (e.g., an element with id="missing")
            var missingNode = doc.GetElementById("missing");
            // If the node is not found, Aspose.SVG returns null – we force an error
            if (missingNode == null)
                throw new DOMException("Node not found", "NotFoundError");
        }
        catch (DOMException ex) when (ex.Code == DOMException.NOT_FOUND_ERR)
        {
            Console.WriteLine($"Caught NOT_FOUND_ERR: {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Any other DOMException
            Console.WriteLine($"Other DOM error ({ex.Code}): {ex.Message}");
        }
    }
}
