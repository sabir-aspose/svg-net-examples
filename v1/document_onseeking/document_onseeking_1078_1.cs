using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> (or <audio>) element.
        // For the demo we just create an empty document – the event wiring is the same.
        Document doc = new Document();

        // Subscribe to the OnSeeking event.
        doc.OnSeeking += Document_OnSeeking;

        // -----------------------------------------------------------------
        // In a real scenario the SVG renderer will fire the event when a
        // media element starts seeking. Here we simulate it by dispatching
        // a custom "seeking" event so the handler can be demonstrated.
        // -----------------------------------------------------------------
        var seekingEvent = doc.CreateEvent("Event");   // generic DOM Event
        seekingEvent.InitEvent("seeking", true, false);
        doc.DispatchEvent(seekingEvent);
    }

    // Event handler that matches the DOMEventHandler delegate.
    private static void Document_OnSeeking(object sender, Event ev)
    {
        Console.WriteLine("OnSeeking event fired for the SVG document.");
        // You can inspect ev.Type, ev.Target, etc. if needed.
    }
}
