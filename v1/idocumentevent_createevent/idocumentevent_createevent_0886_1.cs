using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // Simple listener that writes a message when the event is received
    class MyListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            Console.WriteLine($"Event '{@event.Type}' received.");
        }
    }

    static void Main()
    {
        // 1. Create an empty SVG document (Document implements IDocumentEvent & IEventTarget)
        Document doc = new Document();

        // 2. Register a listener for a "click" event
        doc.AddEventListener("click", new MyListener(), useCapture: false);

        // 3. Create the event via IDocumentEvent
        Event clickEvent = ((IDocumentEvent)doc).CreateEvent("click");

        // 4. Initialise the event (type, bubbles, cancelable)
        clickEvent.InitEvent("click", bubbles: true, cancelable: true);

        // 5. Dispatch the event – it will travel through the DOM and invoke the listener
        bool notCancelled = doc.DispatchEvent(clickEvent);

        Console.WriteLine($"Dispatch returned {(notCancelled ? "true" : "false")} (true = not cancelled).");
    }
}
