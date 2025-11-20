using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // Simple listener that just writes the event type to the console
    class ConsoleListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            Console.WriteLine($"Event received: {@event.Type}");
        }
    }

    static void Main()
    {
        // Load an empty SVG document (or any existing one)
        var svgDoc = new SVGDocument();
        // The root <svg> element is an EventTarget
        var root = svgDoc.RootElement;

        // 1️⃣ Get the IDocumentEvent interface from the document
        var docEvent = (IDocumentEvent)svgDoc;

        // 2️⃣ Create a generic Event object
        Event myEvent = docEvent.CreateEvent("Event");   // "Event" is the generic type name

        // 3️⃣ Initialise the event – name it "custom", make it bubble and cancelable
        myEvent.InitEvent("custom", true, true);

        // 4️⃣ Register a listener on the root element
        root.AddEventListener("custom", new ConsoleListener(), false);

        // 5️⃣ Dispatch the event (now the listener will be invoked)
        root.DispatchEvent(myEvent);
    }
}
