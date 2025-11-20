using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Create a custom event with just the type name.
        var custom = new CustomEvent("my-event");

        // 3. Initialise the event – it will bubble, be cancelable,
        //    and carry a simple string as custom data.
        custom.InitCustomEvent(
            type: "my-event",
            bubbles: true,
            cancelable: true,
            detail: "Hello from CustomEvent!");

        // 4. Register a listener on the document root.
        doc.RootElement.AddEventListener(
            "my-event",
            new EventListener((e) =>
            {
                var ce = (CustomEvent)e;
                Console.WriteLine($"Received '{ce.Type}' with detail: {ce.Detail}");
                // Optionally cancel the default action:
                // e.PreventDefault();
            }),
            useCapture: false);

        // 5. Dispatch the event – it will travel from the root element
        //    (because we attached the listener there).
        doc.RootElement.DispatchEvent(custom);
    }
}

// Simple wrapper to satisfy IEventListener signature.
class EventListener : IEventListener
{
    private readonly Action<Event> _handler;
    public EventListener(Action<Event> handler) => _handler = handler;
    public void HandleEvent(Event @event) => _handler(@event);
}
