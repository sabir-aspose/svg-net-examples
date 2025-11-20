using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class MyListener : IEventListener
{
    public void HandleEvent(Event @event)
    {
        Console.WriteLine($"Event type: {@event.Type}");
        Console.WriteLine($"Bubbles: {@event.Bubbles}, Cancelable: {@event.Cancelable}");

        // Cancel the default action if the event is cancelable
        if (@event.Cancelable)
            @event.PreventDefault();

        // Stop further propagation
        @event.StopPropagation();
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var doc = new Document("sample.svg");

        // 1️⃣ Create a custom event via IDocumentEvent
        var docEvent = (IDocumentEvent)doc;
        Event custom = docEvent.CreateEvent("CustomEvent");

        // 2️⃣ Initialise the event (type, bubbles, cancelable)
        custom.InitEvent("CustomEvent", bubbles: true, cancelable: true);

        // 3️⃣ Register a listener on the document root (or any IEventTarget)
        var root = doc.RootElement as IEventTarget;
        root?.AddEventListener("CustomEvent", new MyListener(), useCapture: false);

        // 4️⃣ Dispatch the event (the DispatchEvent method is part of the DOM API)
        //    Here we only show creation/initialisation; actual dispatch is omitted
        //    because the method is not listed in the provided context.
    }
}
