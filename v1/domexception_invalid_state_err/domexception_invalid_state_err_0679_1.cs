using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Load an SVG file.
            var doc = new SVGDocument("sample.svg");

            // Simulate an invalid‑state scenario: dispose the document
            // and then try to access its root element.
            doc.Dispose();

            // This access will cause a DOMException because the document
            // is no longer usable.
            var root = doc.RootElement;   // <-- throws
        }
        catch (DOMException ex) when (ex.Code == DOMException.INVALID_STATE_ERR)
        {
            // Handle the specific “invalid state” error.
            Console.WriteLine($"Invalid state error ({ex.Name}): {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Other DOMException types.
            Console.WriteLine($"DOM error (code {ex.Code}): {ex.Message}");
        }
    }
}
