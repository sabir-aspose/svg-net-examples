using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // Simple listener that writes the phase of the received event
    class MyListener : IEventListener
    {
        public void HandleEvent(Event ev)
        {
            // The Event class does not expose a Phase property directly,
            // but the constant can be used for comparison when such a
            // property is available (e.g., ev.EventPhase == Event.BubblingPhase).
            // Here we just demonstrate the constant value.
            Console.WriteLine($"Event type: {ev.Type}");
            Console.WriteLine($"BubblingPhase constant value: {Event.BubblingPhase}");
        }
    }

    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Get the root <svg> element – it implements IEventTarget
        IEventTarget root = doc.RootElement;

        // 3. Register the listener for a custom event name ("myEvent").
        //    useCapture = false → the listener will be invoked during the bubbling phase.
        root.AddEventListener("myEvent", new MyListener(), useCapture: false);

        // 4. Create a generic Event instance (via the document’s IDocumentEvent interface)
        var evt = (Event)doc.CreateEvent("Event");
        evt.InitEvent("myEvent", bubbles: true, cancelable: false);

        // 5. Dispatch the event – it will travel from the target up through the
        //    bubbling phase, where our listener runs.
        root.DispatchEvent(evt);
    }
}
