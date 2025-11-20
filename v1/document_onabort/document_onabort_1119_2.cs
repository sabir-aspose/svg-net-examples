using System;
using Aspose.Svg.Dom;          // Document, DOMEventHandler, etc.

class Program
{
    static void Main()
    {
        // Load an SVG file (any existing SVG works)
        Document doc = new Document("sample.svg");

        // Subscribe to the abort event
        doc.OnAbort += Document_OnAbort;

        // -----------------------------------------------------------------
        // In a real scenario the abort event is raised by the library when
        // loading is cancelled.  For a self‑contained demo we raise it
        // manually – this shows that the handler is wired correctly.
        // -----------------------------------------------------------------
        doc.OnAbort?.Invoke(doc, EventArgs.Empty);
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Document_OnAbort(object sender, EventArgs e)
    {
        Console.WriteLine("The SVG document loading was aborted.");
    }
}
