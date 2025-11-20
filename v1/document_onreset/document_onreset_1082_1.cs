using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace the path with your own file)
        var doc = new Document("sample.svg");

        // 2. Attach a handler to the OnReset event
        doc.OnReset += Document_OnReset;

        // 3. (Optional) Simulate a reset – in a real scenario the browser
        //    would fire this event when a <form> is reset.
        //    The DispatchEvent method is available on Node, which Document inherits.
        var resetEvent = doc.CreateEvent("Event");
        resetEvent.InitEvent("reset", true, true);
        doc.DispatchEvent(resetEvent);
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Document_OnReset(object sender, Event ev)
    {
        Console.WriteLine("Document reset event fired.");
    }
}
