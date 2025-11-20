using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // Simple listener that writes the event type to the console
    class ConsoleListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            // The type we passed to InitEvent is the event’s “type”
            Console.WriteLine($"Event received – type: {@event.GetType().Name}");
        }
    }

    static void Main()
    {
        // 1. Load (or create) an SVG document – here we just create an empty one
        Document doc = new Document();

        // 2. Create a generic Event of type "click"
        Event clickEvent = doc.CreateEvent("click");

        // 3. Initialise the event (bubbles = true, cancelable = true)
        clickEvent.InitEvent("click", true, true);

        // 4. Register a listener for the "click" type
        doc.AddEventListener("click", new ConsoleListener(), useCapture: false);

        // 5. Dispatch the event – the listener will be invoked
        doc.DispatchEvent(clickEvent);
    }
}
