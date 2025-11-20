using System;
using Aspose.Svg;
using Aspose.Svg.Events;
using Aspose.Svg.Dom;          // for IAbstractView (if needed)

class Program
{
    static void Main()
    {
        // 1. Create a TimeEvent instance (via the DocumentEvent interface)
        //    In Aspose.SVG the Document implements IEventTarget, so we can use it.
        var document = new SvgDocument();               // the SVG document
        var timeEvent = (TimeEvent)document.CreateEvent("TimeEvent");

        // 2. Initialise the event – we create a repeatEvent with repeat number 3.
        //    The view argument can be null if you do not have a specific view.
        timeEvent.InitTimeEvent(
            typeArg: "repeatEvent",   // event type
            viewArg: null,            // IAbstractView – not required for this demo
            detailArg: 3L);           // repeat count

        // 3. (Optional) Attach a listener to see the event data.
        document.AddEventListener("repeatEvent", new RepeatListener());

        // 4. Dispatch the event – this will invoke the listener.
        document.DispatchEvent(timeEvent);
    }
}

// Simple listener that prints the event details.
class RepeatListener : IEventListener
{
    public void HandleEvent(Event @event)
    {
        var te = @event as TimeEvent;
        Console.WriteLine($"TimeEvent received:");
        Console.WriteLine($"  Type   : {@event.Type}");
        Console.WriteLine($"  Detail : {te?.Detail}");
        Console.WriteLine($"  Timestamp (ms) : {@event.TimeStamp}");
    }
}
