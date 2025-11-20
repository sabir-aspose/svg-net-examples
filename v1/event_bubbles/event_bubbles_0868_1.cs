using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create a generic Event with a custom type name.
        Event myEvent = new Event("myCustomEvent");

        // 2. Initialise the event – make it a bubbling event (true) and cancelable (true).
        //    The InitEvent method is the only way to set the Bubbles flag.
        myEvent.InitEvent(type: "myCustomEvent", bubbles: true, cancelable: true);

        // 3. Read the Bubbles property.
        Console.WriteLine($"Event type: {myEvent.Type}");
        Console.WriteLine($"Bubbles? {myEvent.Bubbles}");   // prints True

        // 4. Create a non‑bubbling event for comparison.
        Event nonBubbling = new Event("noBubble");
        nonBubbling.InitEvent(type: "noBubble", bubbles: false, cancelable: false);
        Console.WriteLine($"Bubbles? {nonBubbling.Bubbles}"); // prints False
    }
}
