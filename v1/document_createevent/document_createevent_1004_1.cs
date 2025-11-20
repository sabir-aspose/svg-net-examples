using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class CreateEventDemo
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new Document("<svg xmlns='http://www.w3.org/2000/svg'></svg>");

        // -----------------------------------------------------------------
        // 1. Create a TimeEvent instance via Document.CreateEvent
        // -----------------------------------------------------------------
        Event ev = doc.CreateEvent("TimeEvent");          // <-- creates the event
        var timeEvent = ev as TimeEvent;                  // cast to the concrete type

        if (timeEvent == null)
        {
            Console.WriteLine("The requested event type is not supported.");
            return;
        }

        // -----------------------------------------------------------------
        // 2. Initialise the event – this must be done before dispatching
        // -----------------------------------------------------------------
        // viewArg can be null when you do not need a specific view.
        timeEvent.InitTimeEvent(
            typeArg: "myTime",   // custom event name
            viewArg: null,       // IAbstractView – not required for this demo
            detailArg: 0L);      // any integer payload you want to carry

        // -----------------------------------------------------------------
        // 3. (Optional) Attach a listener to the root element to see the event
        // -----------------------------------------------------------------
        var root = doc.DocumentElement; // <svg> element implements EventTarget
        root.AddEventListener("myTime", (sender, args) =>
        {
            Console.WriteLine("TimeEvent received on <svg> element.");
        }, useCapture: false);

        // -----------------------------------------------------------------
        // 4. Dispatch the event (DispatchEvent is part of EventTarget)
        // -----------------------------------------------------------------
        root.DispatchEvent(timeEvent);

        // Output:
        // TimeEvent received on <svg> element.
    }
}
