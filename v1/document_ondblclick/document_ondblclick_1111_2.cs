using System;
using Aspose.Svg.Dom;          // Document, DOMEventHandler, DOMEvent
using Aspose.Svg;              // General Aspose.Svg namespace (if needed)

class Program
{
    static void Main()
    {
        // Load an SVG file into a Document object
        var doc = new Document("sample.svg");

        // Subscribe to the double‑click event
        doc.OnDblClick += Doc_OnDblClick;

        // At this point the document would be rendered in a viewer that
        // raises DOM events. For demonstration we can raise the event manually:
        // (In real usage the viewer does this automatically.)
        var fakeEvent = new DOMEvent();   // creates an empty DOMEvent instance
        doc.OnDblClick?.Invoke(doc, fakeEvent);
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Doc_OnDblClick(object sender, DOMEvent e)
    {
        Console.WriteLine("The SVG document was double‑clicked.");
        // You can inspect e.Target, e.CurrentTarget, etc., if needed.
    }
}
