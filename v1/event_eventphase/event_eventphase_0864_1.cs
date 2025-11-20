using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (or create an empty one)
        var doc = new SVGDocument();
        var root = doc.RootElement;               // <svg> element – the event target

        // 2. Register a listener on the root element
        root.AddEventListener("mycustom", new MyListener(), false);

        // 3. Create a custom event via the document's IDocumentEvent interface
        var docEvent = (IDocumentEvent)doc;
        Event custom = docEvent.CreateEvent("Event");   // generic Event type
        custom.InitEvent("mycustom", bubbles: true, cancelable: true);

        // 4. Dispatch the event – it will travel through the DOM
        bool notCancelled = root.DispatchEvent(custom);

        Console.WriteLine($"Event dispatched, default prevented? {!notCancelled}");
        Console.WriteLine($"Target element tag: {custom.Target.NodeName}");
        Console.WriteLine($"CurrentTarget during listener: {custom.CurrentTarget?.NodeName}");
    }

    // Simple listener that implements IEventListener
    private class MyListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            Console.WriteLine($"HandleEvent called for type '{@event.Type}'");
            Console.WriteLine($"  Phase (not exposed) – cannot read EventPhase here");
            Console.WriteLine($"  CurrentTarget: {@event.CurrentTarget?.NodeName}");

            // Example of cancelling the default action
            if (@event.Cancelable)
                @event.PreventDefault();
        }
    }
}
