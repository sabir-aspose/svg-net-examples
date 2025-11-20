using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // -------------------------------------------------
        // 1. Register a listener for a custom event named "my:event"
        // -------------------------------------------------
        root.AddEventListener("my:event", new EventListener((evt) =>
        {
            // Cast to CustomEvent to read the Detail property
            var custom = evt as CustomEvent;
            Console.WriteLine($"Custom data received: {custom?.Detail}");
        }), useCapture: false);

        // -------------------------------------------------
        // 2. Create the custom event and attach custom data
        // -------------------------------------------------
        var myEvent = new CustomEvent("my:event");
        // Initialise the event – the last argument is the custom data
        myEvent.InitCustomEvent(
            type: "my:event",
            bubbles: false,
            cancelable: false,
            detail: "Hello from CustomEvent!");   // <-- custom data

        // -------------------------------------------------
        // 3. Dispatch the event
        // -------------------------------------------------
        root.DispatchEvent(myEvent);
    }
}
