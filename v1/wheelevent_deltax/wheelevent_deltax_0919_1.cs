using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create a simple SVG document (could also be loaded from a file)
        var doc = new SVGDocument();

        // Attach a wheel‑event listener to the root element
        doc.RootElement.AddEventListener("wheel", OnWheel, false);

        // Simulate a wheel event – in real usage the browser/renderer would fire this
        var init = new Dictionary<string, object>
        {
            { "deltaX", 30.0 },          // horizontal movement
            { "deltaY", 0.0 },
            { "deltaMode", WheelEvent.DOM_DELTA_PIXEL }
        };
        var wheelEvent = new WheelEvent("wheel", init);
        doc.RootElement.DispatchEvent(wheelEvent);
    }

    // Event handler that reads DeltaX
    private static void OnWheel(Event ev)
    {
        var we = ev as WheelEvent;
        if (we == null) return;

        Console.WriteLine($"Horizontal wheel delta: {we.DeltaX} (pixels)");
        // Example: use DeltaX to pan a view, adjust zoom, etc.
    }
}
