using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        Document doc = new Document("sample.svg");

        // 2. Subscribe to the OnCancel event
        doc.OnCancel += Doc_OnCancel;

        // 3. (Optional) Manually raise a cancel event for demo purposes.
        //    In real scenarios the browser/renderer triggers it.
        //    Here we create a generic Event and dispatch it.
        var cancelEvent = doc.CreateEvent("Event");   // creates a generic DOM Event
        cancelEvent.InitEvent("cancel", true, true);
        doc.DispatchEvent(cancelEvent);
    }

    // 4. Event handler – runs when the cancel event is fired
    private static void Doc_OnCancel(object sender, Event ev)
    {
        Console.WriteLine("Document cancel event received.");
        // You can inspect ev.Type, ev.Target, etc. if needed.
    }
}
