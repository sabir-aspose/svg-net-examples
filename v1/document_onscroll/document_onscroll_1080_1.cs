using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (replace with your own path)
        var doc = new Document("sample.svg");

        // Subscribe to the scroll event
        doc.OnScroll += Document_OnScroll;

        // At this point the document is ready – any scroll performed in a viewer
        // that hosts the SVG will trigger the handler.
        // For demonstration we simply keep the console alive.
        Console.WriteLine("Scroll the SVG in a viewer to see the event fire.");
        Console.ReadLine();
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void Document_OnScroll(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Document was scrolled at " + DateTime.Now);
    }
}
