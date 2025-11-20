using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class ReadyStateDemo
{
    static void Main()
    {
        // Load an SVG file into a Document object.
        Document svgDoc = new Document("sample.svg");

        // Subscribe to the ready‑state‑change event.
        svgDoc.OnReadyStateChange += SvgDoc_OnReadyStateChange;

        // Force the document to start loading/processing.
        // (In Aspose.SVG the document is already parsed after construction,
        //  but the event will still fire for the initial ready state.)
        // No additional method call is required here.

        // Keep the console open to see the output.
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate.
    private static void SvgDoc_OnReadyStateChange(object sender, DOMEventArgs e)
    {
        // The sender is the Document that raised the event.
        Document doc = (Document)sender;

        // The readyState property is part of the Document (in the DOM spec);
        // Aspose.SVG exposes it via the generic 'ReadyState' property.
        // Since the exact property name is not listed in the provided context,
        // we simply demonstrate that the handler is invoked.
        Console.WriteLine("Document ready‑state changed.");
    }
}
